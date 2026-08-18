using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TaskApi.Services.Interfaces;

namespace TaskApi.Controllers
{
    [ApiController]
    [ApiVersion("1.0", Deprecated = true)]
    [Route("api/v{version:apiVersion}/tasks")]
    public class TasksV1Controller : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksV1Controller(ITaskService taskService)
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
                isCompleted = t.IsCompleted
            });
            return Ok(result);
        }
    }
}