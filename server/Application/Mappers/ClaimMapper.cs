using server.DTOs;
using server.Entities;
namespace server.Mappers;

static class ClaimMapper
{
    public static Claim ToEntity(CreateClaimDto claimDto)
    {
        return new Claim(
            claimDto.firstName,
            claimDto.lastName,
            claimDto.email,
            claimDto.occurredAt
        );
    }
}