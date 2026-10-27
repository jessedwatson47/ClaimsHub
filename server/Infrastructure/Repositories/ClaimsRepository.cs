using server.Entities;
using server.Interfaces;

namespace server.Repositories;
public class ClaimsRepository : IClaimsRepository
{
    private readonly AppDbContext _context;

    public ClaimsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Claim?> GetByIdAsync(int id)
    {

        return await _context.Claims.FindAsync(id);
    }

    public async Task AddAsync(Claim claim)
    {
        await _context.Claims.AddAsync(claim);
        await _context.SaveChangesAsync();
    }

}
