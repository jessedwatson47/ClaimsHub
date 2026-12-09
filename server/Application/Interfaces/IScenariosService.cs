using server.Entities;
using server.DTOs;
namespace server.Interfaces;

public interface IScenariosService
{
    Task<ScenarioDto?> GetById(int id);
    Task<IEnumerable<ScenarioSummaryDto>> GetAll();
}