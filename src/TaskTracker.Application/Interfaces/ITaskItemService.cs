using TaskTracker.Application.DTOs;

namespace TaskTracker.Application.Interfaces;

public interface ITaskItemService
{
    Task<TaskItemDto> CreateTaskAsync(Guid userId, CreateTaskItemDto dto);
    Task<TaskItemDto> UpdateTaskAsync(Guid userId, Guid taskId, UpdateTaskItemDto dto);
    Task DeleteTaskAsync(Guid userId, Guid taskId);
    Task<TaskItemDto?> GetTaskByIdAsync(Guid userId, Guid taskId);
    Task<PagedResultDto<TaskItemDto>> GetTasksAsync(Guid userId, TaskFilterDto filter);
}


