namespace TaskTracker.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ITaskItemRepository TaskItems { get; }
    IUserRepository Users { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

