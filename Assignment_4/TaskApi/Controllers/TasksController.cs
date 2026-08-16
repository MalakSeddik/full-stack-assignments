using Microsoft.AspNetCore.Mvc;
using TaskApi.Models.Entities;
using TaskApi.Services.Interfaces;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_taskService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var task = _taskService.GetById(id);
            return Ok(task);
        }

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            var created = _taskService.Create(task);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
    }
}