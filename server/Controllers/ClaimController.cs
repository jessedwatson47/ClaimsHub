using Microsoft.AspNetCore.Mvc;
using server.DTOs;
using server.Mappers;

namespace server.Controllers;

[ApiController]
[Route("[controller]")]
public class ClaimController : ControllerBase
{
    [HttpPost(Name = "PostClaim")]
    public IActionResult Post(CreateClaimDto claimDto)
    {
        Console.WriteLine(claimDto);
        ClaimMapper.ToEntity(claimDto);
        return Ok();
     
    }
}
