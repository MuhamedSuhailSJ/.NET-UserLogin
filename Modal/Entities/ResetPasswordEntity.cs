using System;

namespace UserLogin.Modal.Entities;

public class UsersResetPasswordEntity
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }

}
