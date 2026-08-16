using TaskApi.Models.Entities;

namespace TaskApi.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        List<TaskItem> GetAll();
        TaskItem? GetById(int id);
        TaskItem Add(TaskItem task);
    }
}