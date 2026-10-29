using server.DTOs;
using server.Entities;
namespace server.Mappers;

static class ClaimMapper
{
    public static Claim ToEntity(CreateClaimDto claimDto)
    {
        return new Claim(
            claimDto.FirstName,
            claimDto.LastName,
            claimDto.Email,
            claimDto.OccurredAt,
            claimDto.PolicyId
        );
    }
}