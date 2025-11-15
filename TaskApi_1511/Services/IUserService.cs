using TaskApi_1511.Models;

namespace TaskApi_1511.Services
{
    public interface IUserService
    {
        Task<User> CreateAsync(User user);
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
    }
}
