using TaskApi.Models;
using TaskApi.Models.Entities;

namespace TaskApi.Services.Interfaces
{
    public interface ITaskService
    {
        PagedResult<TaskItem> GetAll(TaskFilterParams filterParams);
        TaskItem GetById(int id);
        TaskItem Create(TaskItem task);
    }
}