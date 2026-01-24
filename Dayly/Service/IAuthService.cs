
using Dayly.Common;

namespace Dayly.Service;

public interface IAuthService
{
    Task<ServiceResult<LoginResponse>> Login(string email, string password);
    Task<ServiceResult<SignUpResponse>> SignUp(string email, string username, string password);
    Task<ServiceResult<object?>> Logout();
    UserViewModel? GetCurrentUser();
}
