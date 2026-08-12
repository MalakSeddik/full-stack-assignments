using TaskApi.Models.Entities;

namespace TaskApi.Services.Interfaces
{
    public interface ITaskService
    {
        List<TaskItem> GetAll();
        TaskItem GetById(int id);
        TaskItem Create(TaskItem task);
    }
}