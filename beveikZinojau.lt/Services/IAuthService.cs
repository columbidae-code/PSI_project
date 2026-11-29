using beveikZinojau.lt.Services.ServiceHelpers;

namespace beveikZinojau.lt.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> Login(LoginRequest request);
        Task Logout();
        Task<AuthResponse> Register(RegisterRequest request);
    }
}