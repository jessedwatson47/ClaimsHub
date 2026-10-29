using Microsoft.AspNetCore.Mvc;
using server.DTOs;
using server.Mappers;
using server.Services;
using server.Entities;
using server.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace server.Controllers;

[ApiController]
[Route("[controller]")]
public class ScenarioController : ControllerBase
{
    private readonly IScenariosService _scenarioService;

    public ScenarioController(IScenariosService scenarioService)
    {
        _scenarioService = scenarioService;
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

   [HttpGet("all", Name = "GetAll")]
    public async Task<ActionResult<IEnumerable<Scenario>>> GetAll()
    {
        
       
        var scenarios = await _scenarioService.GetAll();

        if (scenarios == null)
        {
            return StatusCode(404, "No scenarios exist.");
        }

        return Ok(scenarios);

    }
}
