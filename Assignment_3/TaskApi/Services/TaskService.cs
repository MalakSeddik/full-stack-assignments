using TaskApi.Exceptions;
using TaskApi.Models.Entities;
using TaskApi.Repositories.Interfaces;
using TaskApi.Services.Interfaces;

namespace TaskApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public List<TaskItem> GetAll()
        {
            return _taskRepository.GetAll();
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