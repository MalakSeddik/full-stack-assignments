using TaskApi.Exceptions;
using TaskApi.Models;
using TaskApi.Models.Entities;
using TaskApi.Repositories.Interfaces;
using TaskApi.Services.Interfaces;

namespace TaskApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        private static readonly Dictionary<string, Func<TaskItem, object>> SortFields =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "title", t => t.Title },
                { "dueDate", t => t.DueDate ?? DateTime.MaxValue },
                { "createdAt", t => t.CreatedAt },
                { "isCompleted", t => t.IsCompleted }
            };

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public PagedResult<TaskItem> GetAll(TaskFilterParams filterParams)
        {
            var query = _taskRepository.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filterParams.Search))
            {
                query = query.Where(t =>
                    t.Title.Contains(filterParams.Search, StringComparison.OrdinalIgnoreCase));
            }

            if (filterParams.IsCompleted.HasValue)
            {
                query = query.Where(t => t.IsCompleted == filterParams.IsCompleted.Value);
            }

            if (filterParams.CreatedAfter.HasValue)
            {
                query = query.Where(t => t.CreatedAt >= filterParams.CreatedAfter.Value);
            }

            if (filterParams.CreatedBefore.HasValue)
            {
                query = query.Where(t => t.CreatedAt <= filterParams.CreatedBefore.Value);
            }

            var sortKey = !string.IsNullOrWhiteSpace(filterParams.SortBy) &&
                          SortFields.ContainsKey(filterParams.SortBy)
                ? filterParams.SortBy
                : "createdAt";

            var sortedItems = query.OrderBy(SortFields[sortKey]).ToList();

            var totalCount = sortedItems.Count;

            var pagedItems = sortedItems
                .Skip((filterParams.Page - 1) * filterParams.PageSize)
                .Take(filterParams.PageSize)
                .ToList();

            return new PagedResult<TaskItem>
            {
                Items = pagedItems,
                TotalCount = totalCount,
                Page = filterParams.Page,
                PageSize = filterParams.PageSize
            };
        }

        public TaskItem GetById(int id)
        {
            var task = _taskRepository.GetById(id);

            if (task == null)
            {
                throw new NotFoundException($"Task with ID {id} was not found.");
            }

            return task;
        }

        public TaskItem Create(TaskItem task)
        {
            var duplicate = _taskRepository.GetAll()
                .FirstOrDefault(t => t.Title == task.Title);

            if (duplicate != null)
            {
                throw new ConflictException($"A task with the title '{task.Title}' already exists.");
            }

            if (task.DueDate.HasValue && task.DueDate.Value < DateTime.UtcNow)
            {
                throw new DueDateInPastException("Due date cannot be in the past.");
            }

            return _taskRepository.Add(task);
        }
    }
}