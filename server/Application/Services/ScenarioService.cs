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

    public async Task<Scenario?> GetById(int id)
    {
        try
        {
            var scenario = await _repository.GetByIdAsync(id);
            return scenario;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
    }

      public async Task<IEnumerable<ScenarioSummaryDto?>> GetAll()
    {
        try
        {
            var scenarios = await _repository.GetAllAsync();
            var scenarioSummaryDtos = scenarios.Select(s => ScenarioMapper.ToSummary(s)).ToList();
            return scenarioSummaryDtos;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
    }
}