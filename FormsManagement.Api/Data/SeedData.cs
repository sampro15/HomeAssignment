using FormsManagement.Api.Models;

namespace FormsManagement.Api.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        // Ensure admin user exists (create if not exists)
        var admin = db.Users.FirstOrDefault(u => u.Email == "admin@example.com");
        if (admin == null)
        {
            admin = new User
            {
                Email = "admin@example.com",
                FullName = "Admin User",
                Role = "Admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!")
            };
            db.Users.Add(admin);
            db.SaveChanges();
        }
    }
}

