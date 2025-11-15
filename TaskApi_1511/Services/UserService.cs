using Microsoft.EntityFrameworkCore;
using TaskApi_1511.Data;
using TaskApi_1511.Models;
using TaskApi_1511.Services;

namespace TaskApi_1511.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db) => _db = db;

        public async Task<User> CreateAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public Task<List<User>> GetAllAsync() => _db.Users.ToListAsync();

        public Task<User?> GetByIdAsync(int id) => _db.Users.FindAsync(id).AsTask();
    }
}
