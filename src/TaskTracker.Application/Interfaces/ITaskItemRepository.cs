using TaskTracker.Application.DTOs;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces;

public interface ITaskItemRepository : IRepository<TaskItem>
{
    Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetFilteredTasksAsync(
        Guid userId, 
        TaskFilterDto filter);
}
