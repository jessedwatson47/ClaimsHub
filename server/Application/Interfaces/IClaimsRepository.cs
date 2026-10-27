using server.Entities;

namespace server.Interfaces;

public interface IClaimsRepository
{
    Task<Claim?> GetByIdAsync(int id);
    Task AddAsync(Claim claim);
}