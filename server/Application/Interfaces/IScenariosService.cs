using server.Entities;
using server.DTOs;
namespace server.Interfaces;

public interface IScenariosService
{
    Task<Scenario?> GetById(int id);
    Task<IEnumerable<ScenarioSummaryDto?>> GetAll();
}