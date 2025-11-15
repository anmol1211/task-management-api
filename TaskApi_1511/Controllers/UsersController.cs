using Microsoft.AspNetCore.Mvc;
using TaskApi_1511.Models;
using TaskApi_1511.Services;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _svc;
        public UsersController(IUserService svc) => _svc = svc;

        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _svc.CreateAsync(user);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _svc.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _svc.GetByIdAsync(id);
            if (user == null) return NotFound(new { message = "User not found" });
            return Ok(user);
        }

        [HttpGet("{userId:int}/tasks")]
        public async Task<IActionResult> GetTasksForUser([FromServices] ITaskService taskService, int userId)
        {
            var tasks = await taskService.GetByUserAsync(userId);
            return Ok(tasks);
        }
    }
}
