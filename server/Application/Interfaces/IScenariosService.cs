using server.Entities;
namespace server.Interfaces;

public interface IScenariosService
{
    Task<Scenario?> GetById(int id);
    Task<IEnumerable<Scenario?>> GetAll();
}