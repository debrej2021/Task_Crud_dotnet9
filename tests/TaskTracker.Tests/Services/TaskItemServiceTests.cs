using FluentAssertions;
using Moq;
using TaskTracker.Application.DTOs;
using TaskTracker.Application.Exceptions;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Enums;
using Xunit;

namespace TaskTracker.Tests.Services;

public class TaskItemServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly TaskItemService _service;

    public TaskItemServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _service = new TaskItemService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CreateTaskAsync_WithValidData_ReturnsTaskDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createDto = new CreateTaskItemDto
        {
            Title = "Test Task",
            Description = "Test Description",
            Priority = Priority.High,
            Status = Domain.Enums.TaskStatus.Pending
        };

        _unitOfWorkMock.Setup(x => x.TaskItems.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _service.CreateTaskAsync(userId, createDto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(createDto.Title);
        result.Description.Should().Be(createDto.Description);
        result.Priority.Should().Be(createDto.Priority);
        result.Status.Should().Be(createDto.Status);
        
        _unitOfWorkMock.Verify(x => x.TaskItems.AddAsync(It.IsAny<TaskItem>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateTaskAsync_WithEmptyTitle_ThrowsValidationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var createDto = new CreateTaskItemDto
        {
            Title = "",
            Description = "Test Description"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateTaskAsync(userId, createDto));
    }

    [Fact]
    public async Task UpdateTaskAsync_WithValidData_ReturnsUpdatedTask()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var existingTask = new TaskItem
        {
            Id = taskId,
            UserId = userId,
            Title = "Original Title",
            Description = "Original Description",
            Status = Domain.Enums.TaskStatus.Pending
        };

        var updateDto = new UpdateTaskItemDto
        {
            Title = "Updated Title",
            Status = Domain.Enums.TaskStatus.InProgress
        };

        _unitOfWorkMock.Setup(x => x.TaskItems.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _service.UpdateTaskAsync(userId, taskId, updateDto);

        // Assert
        result.Title.Should().Be(updateDto.Title);
        result.Status.Should().Be(updateDto.Status.Value);
        _unitOfWorkMock.Verify(x => x.TaskItems.UpdateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task UpdateTaskAsync_WithNonExistentTask_ThrowsNotFoundException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var updateDto = new UpdateTaskItemDto { Title = "Updated" };

        _unitOfWorkMock.Setup(x => x.TaskItems.GetByIdAsync(taskId))
            .ReturnsAsync((TaskItem?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateTaskAsync(userId, taskId, updateDto));
    }

    [Fact]
    public async Task UpdateTaskAsync_WithDifferentUser_ThrowsUnauthorizedException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var differentUserId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var existingTask = new TaskItem
        {
            Id = taskId,
            UserId = differentUserId,
            Title = "Original Title"
        };

        var updateDto = new UpdateTaskItemDto { Title = "Updated" };

        _unitOfWorkMock.Setup(x => x.TaskItems.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _service.UpdateTaskAsync(userId, taskId, updateDto));
    }

    [Fact]
    public async Task DeleteTaskAsync_WithValidTask_DeletesTask()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var existingTask = new TaskItem
        {
            Id = taskId,
            UserId = userId,
            Title = "Task to delete"
        };

        _unitOfWorkMock.Setup(x => x.TaskItems.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        await _service.DeleteTaskAsync(userId, taskId);

        // Assert
        _unitOfWorkMock.Verify(x => x.TaskItems.DeleteAsync(existingTask), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetTaskByIdAsync_WithValidTask_ReturnsTask()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var existingTask = new TaskItem
        {
            Id = taskId,
            UserId = userId,
            Title = "Test Task",
            Description = "Description",
            Status = Domain.Enums.TaskStatus.Pending
        };

        _unitOfWorkMock.Setup(x => x.TaskItems.GetByIdAsync(taskId))
            .ReturnsAsync(existingTask);

        // Act
        var result = await _service.GetTaskByIdAsync(userId, taskId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(taskId);
        result.Title.Should().Be(existingTask.Title);
    }
}


