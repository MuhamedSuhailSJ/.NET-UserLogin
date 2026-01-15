using System;
using UserLogin.Modal.DTOs;
using UserLogin.Modal.Entities;

namespace UserLogin.Services;

public class UserService : IUserService
{
    private static List<UsersResetPasswordEntity> _users = new List<UsersResetPasswordEntity>
    {
        new UsersResetPasswordEntity { Id = 1, Email = "admin@test.com", Password = "OldPassword123" },
        new UsersResetPasswordEntity { Id = 2, Email = "user@test.com", Password = "MySecretPassword" }
    };

    public ResetPasswordReponseDto ResetPassword(ResetPasswordRequestDto request)
    {
        var user = _users.FirstOrDefault(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));
        if (user == null)
        {
            return new ResetPasswordReponseDto
            {
                Success = false,
                Message = "User not found."
            };
        }

        string newPassword = GenerateRandomPassword();

        user.Password = newPassword;

        return new ResetPasswordReponseDto
        {
            Success = true,
            NewPassword = newPassword,
            Message = "Password reset successfully."
        };
    }
    private string GenerateRandomPassword()
    {
        return "AutoPass-" + Guid.NewGuid().ToString().Substring(0, 8);
    }
}
