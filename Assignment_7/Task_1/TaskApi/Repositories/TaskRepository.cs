using TaskApi.Models.Entities;
using TaskApi.Repositories.Interfaces;

namespace TaskApi.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private static List<TaskItem> _tasks = new List<TaskItem>();
        private static int _nextId = 1;

        public List<TaskItem> GetAll()
        {
            return _tasks;
        }

        public TaskItem? GetById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public TaskItem Add(TaskItem task)
        {
            task.Id = _nextId;
            _nextId++;
            task.CreatedAt = DateTime.UtcNow;
            _tasks.Add(task);
            return task;
        }
    }
}