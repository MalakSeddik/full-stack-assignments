using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TaskApi.Services.Interfaces;

namespace TaskApi.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/tasks")]
    public class TasksV2Controller : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksV2Controller(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var tasks = _taskService.GetAll();
            var result = tasks.Select(t => new
            {
                id = t.Id,
                title = t.Title,
                status = t.IsCompleted ? "completed" : "pending",
                dueDate = t.DueDate,
                createdAt = t.CreatedAt
            });
            return Ok(result);
        }
    }
}