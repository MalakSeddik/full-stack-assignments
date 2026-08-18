using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;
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
        public IActionResult GetAll([FromQuery] TaskFilterParams filterParams)
        {
            var pagedResult = _taskService.GetAll(filterParams);

            var result = new
            {
                items = pagedResult.Items.Select(t => new
                {
                    id = t.Id,
                    title = t.Title,
                    status = t.IsCompleted ? "completed" : "pending",
                    dueDate = t.DueDate,
                    createdAt = t.CreatedAt
                }),
                totalCount = pagedResult.TotalCount,
                page = pagedResult.Page,
                pageSize = pagedResult.PageSize,
                totalPages = pagedResult.TotalPages,
                hasNextPage = pagedResult.HasNextPage,
                hasPreviousPage = pagedResult.HasPreviousPage
            };

            return Ok(result);
        }
    }
}