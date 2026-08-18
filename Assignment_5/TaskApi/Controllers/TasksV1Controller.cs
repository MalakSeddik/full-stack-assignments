using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;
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
        public IActionResult GetAll([FromQuery] TaskFilterParams filterParams)
        {
            var pagedResult = _taskService.GetAll(filterParams);

            var result = new
            {
                items = pagedResult.Items.Select(t => new
                {
                    id = t.Id,
                    title = t.Title,
                    isCompleted = t.IsCompleted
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