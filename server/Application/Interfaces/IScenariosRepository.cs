using server.Entities;

namespace server.Interfaces;

public interface IScenariosRepository
{
    Task<Scenario?> GetByIdAsync(int id);
    Task<IEnumerable<Scenario>> GetAllAsync();
}