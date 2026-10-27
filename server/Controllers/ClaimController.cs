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
public class ClaimController : ControllerBase
{
    private readonly IClaimsService _claimsService;

    public ClaimController(IClaimsService claimsService)
    {
        _claimsService = claimsService;
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var claim = await _claimsService.GetById(id);

        if (claim == null)
        {
            return StatusCode(404, $"Couldn't find claim with id {id}");
        }
        return Ok(claim);
    }

    [HttpPost(Name = "PostClaim")]
    public async Task<IActionResult> Post(CreateClaimDto claimDto)
    {
        
        Claim claim = ClaimMapper.ToEntity(claimDto);
        Console.WriteLine(claim.OccurredAt);
        var createdClaim = await _claimsService.CreateClaim(claim);

        if (createdClaim == null)
        {
            return StatusCode(500, "Failed to create claim");
        }

        return CreatedAtAction(nameof(GetById), new { id = createdClaim.ClaimId }, createdClaim);

    }
}
