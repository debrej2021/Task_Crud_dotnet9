using TaskTracker.Application.DTOs;
using TaskTracker.Application.Exceptions;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Services;

public class TaskItemService : ITaskItemService
{
    private readonly IUnitOfWork _unitOfWork;

    public TaskItemService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskItemDto> CreateTaskAsync(Guid userId, CreateTaskItemDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            throw new ValidationException("Title", "Title is required");
        }

        if (dto.DueDate == default(DateTime))
        {
            throw new ValidationException("DueDate", "Due date is required");
        }

        if (dto.DueDate < DateTime.UtcNow.Date)
        {
            throw new ValidationException("DueDate", "Due date cannot be in the past");
        }

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.TaskItems.AddAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(task);
    }

    public async Task<TaskItemDto> UpdateTaskAsync(Guid userId, Guid taskId, UpdateTaskItemDto dto)
    {
        var task = await _unitOfWork.TaskItems.GetByIdAsync(taskId);
        
        if (task == null)
        {
            throw new NotFoundException(nameof(TaskItem), taskId);
        }

        if (task.UserId != userId)
        {
            throw new UnauthorizedException("You don't have permission to update this task");
        }

        if (dto.Title != null)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ValidationException("Title", "Title cannot be empty");
            }
            task.Title = dto.Title;
        }

        if (dto.Description != null)
        {
            task.Description = dto.Description;
        }

        if (dto.Status.HasValue)
        {
            task.Status = dto.Status.Value;
        }

        if (dto.Priority.HasValue)
        {
            task.Priority = dto.Priority.Value;
        }

        if (dto.DueDate.HasValue)
        {
            if (dto.DueDate.Value < DateTime.UtcNow.Date)
            {
                throw new ValidationException("DueDate", "Due date cannot be in the past");
            }
            task.DueDate = dto.DueDate.Value;
        }

        task.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.TaskItems.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(task);
    }

    public async Task DeleteTaskAsync(Guid userId, Guid taskId)
    {
        var task = await _unitOfWork.TaskItems.GetByIdAsync(taskId);
        
        if (task == null)
        {
            throw new NotFoundException(nameof(TaskItem), taskId);
        }

        if (task.UserId != userId)
        {
            throw new UnauthorizedException("You don't have permission to delete this task");
        }

        await _unitOfWork.TaskItems.DeleteAsync(task);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<TaskItemDto?> GetTaskByIdAsync(Guid userId, Guid taskId)
    {
        var task = await _unitOfWork.TaskItems.GetByIdAsync(taskId);
        
        if (task == null)
        {
            return null;
        }

        if (task.UserId != userId)
        {
            throw new UnauthorizedException("You don't have permission to view this task");
        }

        return MapToDto(task);
    }

    public async Task<PagedResultDto<TaskItemDto>> GetTasksAsync(Guid userId, TaskFilterDto filter)
    {
        var (items, totalCount) = await _unitOfWork.TaskItems.GetFilteredTasksAsync(userId, filter);

        return new PagedResultDto<TaskItemDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    private static TaskItemDto MapToDto(TaskItem task)
    {
        return new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}

