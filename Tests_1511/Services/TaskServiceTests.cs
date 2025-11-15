using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TaskApi_1511.Data;
using TaskApi_1511.Models;
using TaskApi_1511.Services;
using Xunit;

public class TaskServiceTests
{
    private AppDbContext GetDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateTask_Should_Add_New_Task()
    {
        // Arrange
        var db = GetDb();
        var service = new TaskService(db);

        var task = new TaskItem
        {
            Title = "Test Task",
            Description = "Sample",
            Status = "To Do"
        };

        // Act
        var created = await service.CreateAsync(task);

        // Assert
        Assert.NotNull(created);
        Assert.Equal("Test Task", created.Title);
        Assert.True(created.Id > 0);
    }

    [Fact]
    public async Task UpdateTask_Should_Modify_Existing_Task()
    {
        var db = GetDb();
        var service = new TaskService(db);

        // Seed
        var item = new TaskItem
        {
            Title = "Old",
            Description = "Test",
            Status = "To Do"
        };
        db.Tasks.Add(item);
        await db.SaveChangesAsync();

        // Act
        item.Title = "Updated";
        var updated = await service.UpdateAsync(item.Id, item);

        Assert.Equal("Updated", updated.Title);
    }

    //[Fact]
    //public async Task AssignUser_Should_Assign_User_To_Task()
    //{
    //    var db = GetDb();
    //    var service = new TaskService(db);

    //    var user = new User { Name = "Anmol" };
    //    db.Users.Add(user);

    //    var task = new TaskItem { Title = "New", Status = "To Do" };
    //    db.Tasks.Add(task);

    //    await db.SaveChangesAsync();

    //    // Act
    //    var updated = await service.AssignUserAsync(task.Id, user.Id);

    //    // Assert
    //    Assert.Equal(user.Id, updated.AssignedUserId);
    //}

    [Fact]
    public async Task GetAllTasks_Should_Return_List()
    {
        var db = GetDb();
        var service = new TaskService(db);

        db.Tasks.Add(new TaskItem { Title = "A", Status = "To Do" });
        db.Tasks.Add(new TaskItem { Title = "B", Status = "To Do" });

        await db.SaveChangesAsync();

        // Act
        var list = await service.GetAllAsync();

        Assert.Equal(2, list.Count);
    }
}
