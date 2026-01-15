using System;
using UserLogin.Modal.DTOs;

namespace UserLogin.Services;

public interface IUserService
{
    ResetPasswordReponseDto ResetPassword(ResetPasswordRequestDto request);
}
