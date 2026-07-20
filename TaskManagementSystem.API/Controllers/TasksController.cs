using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagementSystem.API.Data;
using TaskManagementSystem.API.DTO.TaskManagementSystem.API.DTOs;
using TaskManagementSystem.API.DTOs;
using TaskManagementSystem.API.Models;

namespace TaskManagementSystem.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }


        // GET: api/tasks
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            int userId = GetUserId();

            var tasks = await _context.Tasks
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return Ok(tasks);
        }



        // GET: api/tasks/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            int userId = GetUserId();

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId
                );

            if (task == null)
            {
                return NotFound("Task not found.");
            }

            return Ok(task);
        }




        // POST: api/tasks
        [HttpPost]
        public async Task<IActionResult> CreateTask(TaskDto dto)
        {
            int userId = GetUserId();

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,

                UserId = userId,

                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };


            _context.Tasks.Add(task);

            await _context.SaveChangesAsync();


            return Ok(task);
        }





        // PUT: api/tasks/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(
            int id,
            TaskDto dto)
        {
            int userId = GetUserId();


            var task = await _context.Tasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId
                );


            if (task == null)
            {
                return NotFound("Task not found.");
            }


            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.UpdatedAt = DateTime.Now;


            await _context.SaveChangesAsync();


            return Ok(task);
        }





        // DELETE: api/tasks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            int userId = GetUserId();


            var task = await _context.Tasks
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId
                );


            if (task == null)
            {
                return NotFound("Task not found.");
            }


            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync();


            return Ok(new
            {
                message = "Task deleted successfully"
            });
        }





        private int GetUserId()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );


            if (string.IsNullOrEmpty(userId))
            {
                throw new UnauthorizedAccessException(
                    "User ID missing from JWT token."
                );
            }


            return int.Parse(userId);
        }
    }
}