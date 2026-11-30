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
public class PolicyController : ControllerBase
{
    private readonly IPoliciesService _policiesService;

    public PolicyController(IPoliciesService policiesService)
    {
        _policiesService = policiesService;
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var claim = await _policiesService.GetById(id);

        if (claim == null)
        {
            return StatusCode(404, $"Couldn't find claim with id {id}");
        }
        return Ok(claim);
    }

    [HttpGet("all", Name = "GetAllPolicies")]
    public async Task<ActionResult<IEnumerable<Policy>>> GetAll()
    {
        
       
        var policies = await _policiesService.GetAll();

        if (policies == null)
        {
            return StatusCode(404, "No policies exist.");
        }

        return Ok(policies);

    }
}
