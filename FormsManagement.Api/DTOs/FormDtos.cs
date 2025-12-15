namespace FormsManagement.Api.DTOs;

public record FormSubmissionRequest(
    string Field1,
    string Field2,
    string? Field3,
    string? Field4,
    string? Field5
);

public record FormSubmissionResponse(
    int Id,
    int UserId,
    string UserEmail,
    string UserName,
    string Field1,
    string Field2,
    string? Field3,
    string? Field4,
    string? Field5,
    DateTime SubmittedAt
);

