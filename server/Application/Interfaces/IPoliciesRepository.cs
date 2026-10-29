using server.Entities;

namespace server.Interfaces;

public interface IPoliciesRepository
{
    Task<Policy?> GetByIdAsync(int id);
    Task<IEnumerable<Policy>> GetAllAsync();
}