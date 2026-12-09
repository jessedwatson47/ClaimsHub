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
    private readonly IEobDocumentService _eobDocumentService;

    public ScenarioController(IScenariosService scenarioService, IAdjudicationService adjudicationService, IEobDocumentService eobDocumentService)
    {
        _scenarioService = scenarioService;
        _adjudicationService = adjudicationService;
        _eobDocumentService = eobDocumentService;
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var scenario = await _scenarioService.GetById(id);

        if (scenario == null)
        {
            return NotFound($"Couldn't find scenario with id {id}");
        }
        return Ok(scenario);
    }

   [HttpGet("all", Name = "GetAllScenarioSummaries")]
    public async Task<ActionResult<IEnumerable<ScenarioSummaryDto>>> GetAll()
    {
    
        var scenarios = await _scenarioService.GetAll();

        if (scenarios == null)
        {
            return NotFound("No scenarios exists");
        }

        return Ok(scenarios);

    }

     [HttpGet("{id}/eob", Name = "GetEobForScenarioId")]
    public async Task<ActionResult<AdjudicationResult>> GetEobById(int id)
    {
    
        var scenario = await _scenarioService.GetById(id);

        if (scenario == null)
        {
            return NotFound($"Couldn't find scenario with id {id}");
        }

        var eob = await _adjudicationService.AdjudicateAsync(id);

        return Ok(eob);
    }

    [HttpGet("{id}/eob/pdf", Name = "GetEobPdfForScenarioId")]
    public async Task<IActionResult> GetEobPdfById(int id)
    {
        var pdf = await _eobDocumentService.GenerateEobPdfAsync(id);
        if (pdf is null) return NotFound($"Couldn't find scenario with id {id}");

        return File(pdf, "application/pdf", "eob.pdf");
    }
}
