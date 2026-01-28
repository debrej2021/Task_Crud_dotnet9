using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}


