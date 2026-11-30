using Microsoft.AspNetCore.Mvc;
using server.DTOs;
using server.Mappers;
using server.Services;
using server.Entities;
using server.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using server.Result;

namespace server.Controllers;

[ApiController]
[Route("[controller]")]
public class ScenarioController : ControllerBase
{
    private readonly IScenariosService _scenarioService;
    private readonly IAdjudicationService _adjudicationService;

    public ScenarioController(IScenariosService scenarioService, IAdjudicationService adjudicationService)
    {
        _scenarioService = scenarioService;
        _adjudicationService = adjudicationService;
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var scenario = await _scenarioService.GetById(id);

        if (scenario == null)
        {
            return StatusCode(404, $"Couldn't find scenario with id {id}");
        }
        return Ok(scenario);
    }

   [HttpGet("all", Name = "GetAllScenarioSummaries")]
    public async Task<ActionResult<IEnumerable<ScenarioSummaryDto>>> GetAll()
    {
    
        var scenarios = await _scenarioService.GetAll();

        if (scenarios == null)
        {
            return StatusCode(404, "No scenarios exist.");
        }

        return Ok(scenarios);

    }

     [HttpGet("{id}/eob", Name = "GetEobForScenarioId")]
    public async Task<ActionResult<AdjudicationResult>> GetEobById(int id)
    {
    
        var scenario = await _scenarioService.GetById(id);

        if (scenario == null)
        {
            return StatusCode(404, "No scenario exists.");
        }

        var eob = await _adjudicationService.Calculate(scenario);

        return Ok(eob);
    }
}
