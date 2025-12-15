namespace FormsManagement.Api.Models;

public class FormSubmission
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    // Form fields - you can customize these based on your requirements
    public string Field1 { get; set; } = default!;
    public string Field2 { get; set; } = default!;
    public string? Field3 { get; set; }
    public string? Field4 { get; set; }
    public string? Field5 { get; set; }
    
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}

