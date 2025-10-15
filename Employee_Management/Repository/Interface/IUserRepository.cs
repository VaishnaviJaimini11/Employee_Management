using Employee_Management.Model;

namespace Employee_Management.Repository.Interface
{
    public interface IUserRepository
    {
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> CreateUserAsync(User user);
        Task<bool> UsernameExistsAsync(string username);
    }
}
