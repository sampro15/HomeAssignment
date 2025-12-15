namespace FormsManagement.Api.DTOs;

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Email, string Password, string ConfirmPassword, string FullName);

public record LoginResponse(string Token, UserInfo User);

public record UserInfo(int Id, string Email, string FullName, string Role);

