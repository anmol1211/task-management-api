using Microsoft.AspNetCore.Mvc;
using TaskApi_1511.Models;
using TaskApi_1511.Services;

namespace TaskApi_1511.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _svc;
        public TasksController(ITaskService svc) => _svc = svc;

        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _svc.CreateAsync(task);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var t = await _svc.GetByIdAsync(id);
            if (t == null) return NotFound(new { message = "Task not found" });
            return Ok(t);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, TaskItem task)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await _svc.UpdateAsync(id, task);
            if (updated == null) return NotFound(new { message = "Task not found" });
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _svc.DeleteAsync(id);
            if (!ok) return NotFound(new { message = "Task not found" });
            return NoContent();
        }
    }
}
