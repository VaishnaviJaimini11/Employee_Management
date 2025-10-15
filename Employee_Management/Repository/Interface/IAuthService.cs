using Employee_Management.DTO;
using Employee_Management.Model;

namespace Employee_Management.Repository.Interface
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<User> RegisterAsync(RegisterRequest request);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
