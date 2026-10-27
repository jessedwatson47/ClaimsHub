using server.Entities;
namespace server.Interfaces;

public interface IClaimsService
{
    Task<Claim?> CreateClaim(Claim claim);
    Task<Claim?> GetById(int id);
}