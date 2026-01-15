using System;

namespace UserLogin.Modal.DTOs;

public class ResetPasswordRequestDto
{
    public required string Email { get; set; }
}

public class ResetPasswordReponseDto
{
    public bool Success { get; set; }
    public string? NewPassword { get; set; }
    public string? Message { get; set; }
}
