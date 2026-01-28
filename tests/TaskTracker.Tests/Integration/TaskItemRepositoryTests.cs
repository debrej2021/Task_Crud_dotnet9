using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.DTOs;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Enums;
using TaskTracker.Infrastructure.Data;
using TaskTracker.Infrastructure.Repositories;
using Xunit;

namespace TaskTracker.Tests.Integration;

public class TaskItemRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly TaskItemRepository _repository;

    public TaskItemRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new TaskItemRepository(_context);
    }

    [Fact]
    public async Task GetFilteredTasksAsync_WithStatusFilter_ReturnsFilteredTasks()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tasks = new List<TaskItem>
        {
            new() { Id = Guid.NewGuid(), UserId = userId, Title = "Task 1", Status = Domain.Enums.TaskStatus.Pending, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), UserId = userId, Title = "Task 2", Status = Domain.Enums.TaskStatus.InProgress, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), UserId = userId, Title = "Task 3", Status = Domain.Enums.TaskStatus.Completed, CreatedAt = DateTime.UtcNow }
        };

        await _context.TaskItems.AddRangeAsync(tasks);
        await _context.SaveChangesAsync();

        var filter = new TaskFilterDto
        {
            Status = Domain.Enums.TaskStatus.Pending,
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var (items, totalCount) = await _repository.GetFilteredTasksAsync(userId, filter);

        // Assert
        items.Should().HaveCount(1);
        items.First().Status.Should().Be(Domain.Enums.TaskStatus.Pending);
        totalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetFilteredTasksAsync_WithSearchTerm_ReturnsMatchingTasks()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tasks = new List<TaskItem>
        {
            new() { Id = Guid.NewGuid(), UserId = userId, Title = "Important Meeting", Description = "Discuss project", Status = Domain.Enums.TaskStatus.Pending, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), UserId = userId, Title = "Code Review", Description = "Review pull requests", Status = Domain.Enums.TaskStatus.Pending, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), UserId = userId, Title = "Lunch Break", Description = "Important meeting with team", Status = Domain.Enums.TaskStatus.Pending, CreatedAt = DateTime.UtcNow }
        };

        await _context.TaskItems.AddRangeAsync(tasks);
        await _context.SaveChangesAsync();

        var filter = new TaskFilterDto
        {
            SearchTerm = "important",
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var (items, totalCount) = await _repository.GetFilteredTasksAsync(userId, filter);

        // Assert
        items.Should().HaveCount(2);
        totalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetFilteredTasksAsync_WithPagination_ReturnsPaginatedResults()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var tasks = Enumerable.Range(1, 15).Select(i => new TaskItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = $"Task {i}",
            Status = Domain.Enums.TaskStatus.Pending,
            CreatedAt = DateTime.UtcNow.AddMinutes(-i)
        }).ToList();

        await _context.TaskItems.AddRangeAsync(tasks);
        await _context.SaveChangesAsync();

        var filter = new TaskFilterDto
        {
            PageNumber = 2,
            PageSize = 5
        };

        // Act
        var (items, totalCount) = await _repository.GetFilteredTasksAsync(userId, filter);

        // Assert
        items.Should().HaveCount(5);
        totalCount.Should().Be(15);
    }

    [Fact]
    public async Task GetFilteredTasksAsync_WithDifferentUser_ReturnsOnlyUserTasks()
    {
        // Arrange
        var user1Id = Guid.NewGuid();
        var user2Id = Guid.NewGuid();
        
        var tasks = new List<TaskItem>
        {
            new() { Id = Guid.NewGuid(), UserId = user1Id, Title = "User 1 Task", Status = Domain.Enums.TaskStatus.Pending, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), UserId = user2Id, Title = "User 2 Task", Status = Domain.Enums.TaskStatus.Pending, CreatedAt = DateTime.UtcNow }
        };

        await _context.TaskItems.AddRangeAsync(tasks);
        await _context.SaveChangesAsync();

        var filter = new TaskFilterDto { PageNumber = 1, PageSize = 10 };

        // Act
        var (items, totalCount) = await _repository.GetFilteredTasksAsync(user1Id, filter);

        // Assert
        items.Should().HaveCount(1);
        items.First().UserId.Should().Be(user1Id);
        totalCount.Should().Be(1);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}


