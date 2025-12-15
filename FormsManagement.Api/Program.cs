using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using FormsManagement.Api.Data;
using FormsManagement.Api.DTOs;
using FormsManagement.Api.Models;
using FormsManagement.Api.Options;
using FormsManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure JSON options for camelCase
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

// CORS - Allow all localhost ports for development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.SetIsOriginAllowed(origin => 
        {
            // Allow any localhost port
            return origin.StartsWith("http://localhost:") || origin.StartsWith("https://localhost:");
        })
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// EF Core
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Options + Services
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddSingleton<JwtTokenService>();

// EPPlus License Context (for non-commercial use)
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

// Authentication (JWT)
var jwtSection = builder.Configuration.GetSection("Jwt");
var signingKey = Encoding.UTF8.GetBytes(jwtSection["Key"]!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false; // dev only
        options.SaveToken = true;
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(signingKey),
            ClockSkew = TimeSpan.FromSeconds(5)
        };
    });

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

// Apply migrations + seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    SeedData.Initialize(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS BEFORE other middleware
app.UseCors();

// Only use HTTPS redirection in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Critical order:
app.UseAuthentication();
app.UseAuthorization();

//Health check
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

//Auth endpoints
app.MapPost("/auth/login", async (LoginRequest req, AppDbContext db, JwtTokenService tokenService) =>
{
    if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
        return Results.BadRequest(new { message = "Email and password are required" });

    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
    if (user is null) 
        return Results.Json(new { message = "Invalid email or password" }, statusCode: 401);

    var ok = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
    if (!ok) 
        return Results.Json(new { message = "Invalid email or password" }, statusCode: 401);

    var jwt = tokenService.CreateToken(user);
    return Results.Ok(new LoginResponse(jwt, new UserInfo(user.Id, user.Email, user.FullName, user.Role)));
});

app.MapPost("/auth/register", async (RegisterRequest req, AppDbContext db, JwtTokenService tokenService) =>
{
    // Validation
    if (req.Password != req.ConfirmPassword)
        return Results.BadRequest(new { message = "Passwords do not match" });

    if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
        return Results.BadRequest(new { message = "Email and password are required" });

    if (req.Password.Length < 6)
        return Results.BadRequest(new { message = "Password must be at least 6 characters" });

    // Check if user exists
    if (await db.Users.AnyAsync(u => u.Email == req.Email))
        return Results.BadRequest(new { message = "Email already exists" });

    // Create user
    var user = new User
    {
        Email = req.Email,
        FullName = req.FullName,
        Role = "User",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
    };

    db.Users.Add(user);
    await db.SaveChangesAsync();

    // Auto-login after registration
    var jwt = tokenService.CreateToken(user);
    return Results.Ok(new LoginResponse(jwt, new UserInfo(user.Id, user.Email, user.FullName, user.Role)));
});


//Form Submission endpoints
app.MapPost("/forms/submit", async (FormSubmissionRequest req, ClaimsPrincipal user, AppDbContext db) =>
{
    var userId = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Validation
    if (string.IsNullOrWhiteSpace(req.Field1) || string.IsNullOrWhiteSpace(req.Field2))
        return Results.BadRequest(new { message = "Field1 and Field2 are required" });

    var submission = new FormSubmission
    {
        UserId = userId,
        Field1 = req.Field1,
        Field2 = req.Field2,
        Field3 = req.Field3,
        Field4 = req.Field4,
        Field5 = req.Field5
    };

    db.FormSubmissions.Add(submission);
    await db.SaveChangesAsync();

    return Results.Ok(new { message = "Form submitted successfully", id = submission.Id });
}).RequireAuthorization();


//Admin endpoints
app.MapGet("/admin/submissions", async (AppDbContext db) =>
{
    var submissions = await db.FormSubmissions
        .Include(s => s.User)
        .OrderByDescending(s => s.SubmittedAt)
        .Select(s => new FormSubmissionResponse(
            s.Id,
            s.UserId,
            s.User.Email,
            s.User.FullName,
            s.Field1,
            s.Field2,
            s.Field3,
            s.Field4,
            s.Field5,
            s.SubmittedAt
        ))
        .ToListAsync();

    return Results.Ok(submissions);
}).RequireAuthorization("AdminOnly");

app.MapGet("/admin/submissions/{id}", async (int id, AppDbContext db) =>
{
    var submission = await db.FormSubmissions
        .Include(s => s.User)
        .Where(s => s.Id == id)
        .Select(s => new FormSubmissionResponse(
            s.Id,
            s.UserId,
            s.User.Email,
            s.User.FullName,
            s.Field1,
            s.Field2,
            s.Field3,
            s.Field4,
            s.Field5,
            s.SubmittedAt
        ))
        .FirstOrDefaultAsync();

    if (submission is null)
        return Results.NotFound();

    return Results.Ok(submission);
}).RequireAuthorization("AdminOnly");

app.MapDelete("/admin/submissions/{id}", async (int id, AppDbContext db) =>
{
    var submission = await db.FormSubmissions.FindAsync(id);
    if (submission is null)
        return Results.NotFound(new { message = "Submission not found" });

    db.FormSubmissions.Remove(submission);
    await db.SaveChangesAsync();

    return Results.Ok(new { message = "Submission deleted successfully" });
}).RequireAuthorization("AdminOnly");

app.MapGet("/admin/submissions/export", async (AppDbContext db) =>
{
    var submissions = await db.FormSubmissions
        .Include(s => s.User)
        .OrderByDescending(s => s.SubmittedAt)
        .ToListAsync();

    using var package = new ExcelPackage();
    var worksheet = package.Workbook.Worksheets.Add("Submissions");

    // Headers
    worksheet.Cells[1, 1].Value = "ID";
    worksheet.Cells[1, 2].Value = "User Email";
    worksheet.Cells[1, 3].Value = "User Name";
    worksheet.Cells[1, 4].Value = "Field 1";
    worksheet.Cells[1, 5].Value = "Field 2";
    worksheet.Cells[1, 6].Value = "Field 3";
    worksheet.Cells[1, 7].Value = "Field 4";
    worksheet.Cells[1, 8].Value = "Field 5";
    worksheet.Cells[1, 9].Value = "Submitted At";

    // Style headers
    using (var range = worksheet.Cells[1, 1, 1, 9])
    {
        range.Style.Font.Bold = true;
        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
    }

    // Data
    for (int i = 0; i < submissions.Count; i++)
    {
        var row = i + 2;
        var s = submissions[i];
        worksheet.Cells[row, 1].Value = s.Id;
        worksheet.Cells[row, 2].Value = s.User.Email;
        worksheet.Cells[row, 3].Value = s.User.FullName;
        worksheet.Cells[row, 4].Value = s.Field1;
        worksheet.Cells[row, 5].Value = s.Field2;
        worksheet.Cells[row, 6].Value = s.Field3 ?? "";
        worksheet.Cells[row, 7].Value = s.Field4 ?? "";
        worksheet.Cells[row, 8].Value = s.Field5 ?? "";
        worksheet.Cells[row, 9].Value = s.SubmittedAt.ToString("yyyy-MM-dd HH:mm:ss");
    }

    // Auto-fit columns
    worksheet.Cells.AutoFitColumns();

    var stream = new MemoryStream();
    package.SaveAs(stream);
    stream.Position = 0;

    return Results.File(
        stream.ToArray(),
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"submissions_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx"
    );
}).RequireAuthorization("AdminOnly");

app.Run();
