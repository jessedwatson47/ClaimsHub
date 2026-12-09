namespace server.Services;
using server.Interfaces;
using server.Entities;
using server.Result;
using server.DTOs;
using server.Mappers;
public class ScenarioService : IScenariosService
{
    private readonly IScenariosRepository _repository;

    public ScenarioService(IScenariosRepository repository)
    {
        _repository = repository;
    }

    public async Task<ScenarioDto?> GetById(int id)
    {
        var scenario = await _repository.GetByIdAsync(id);
        if (scenario is null) return null;

        return ScenarioMapper.ToScenario(scenario);
    }

      public async Task<IEnumerable<ScenarioSummaryDto>> GetAll()
    {
        var scenarios = await _repository.GetAllAsync();
        var scenarioSummaryDtos = scenarios.Select(s => ScenarioMapper.ToSummary(s)).ToList();
        
        return scenarioSummaryDtos;
    }
}