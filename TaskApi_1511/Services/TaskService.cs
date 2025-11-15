using Microsoft.EntityFrameworkCore;
using TaskApi_1511.Data;
using TaskApi_1511.Models;
using TaskApi_1511.Services;

namespace TaskApi_1511.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;
        public TaskService(AppDbContext db) => _db = db;

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            if (task.AssignedUserId.HasValue)
            {
                var user = await _db.Users.FindAsync(task.AssignedUserId.Value);
                if (user == null) throw new KeyNotFoundException("Assigned user does not exist");
            }
            if (string.IsNullOrWhiteSpace(task.Status))
                task.Status = "To Do";
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return task;
        }

        public Task<List<TaskItem>> GetAllAsync() => _db.Tasks.Include(t => t.AssignedUser).ToListAsync();

        public Task<TaskItem?> GetByIdAsync(int id) => _db.Tasks.Include(t => t.AssignedUser).FirstOrDefaultAsync(t => t.Id == id);

        public async Task<TaskItem?> UpdateAsync(int id, TaskItem task)
        {
            var existing = await _db.Tasks.FindAsync(id);
            if (existing == null) return null;

            if (task.AssignedUserId.HasValue)
            {
                var user = await _db.Users.FindAsync(task.AssignedUserId.Value);
                if (user == null) throw new KeyNotFoundException("Assigned user does not exist");
            }

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.Status = task.Status;
            existing.AssignedUserId = task.AssignedUserId;

            await _db.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.Tasks.FindAsync(id);
            if (existing == null) return false;
            _db.Tasks.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }

        public Task<List<TaskItem>> GetByUserAsync(int userId) => _db.Tasks
            .Where(t => t.AssignedUserId == userId)
            .Include(t => t.AssignedUser)
            .ToListAsync();
    }
}
