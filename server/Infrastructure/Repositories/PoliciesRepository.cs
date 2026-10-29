using Microsoft.EntityFrameworkCore;
using server.Entities;
using server.Interfaces;

namespace server.Repositories;
public class PoliciesRepository : IPoliciesRepository
{
    private readonly AppDbContext _context;

    public PoliciesRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Policy?> GetByIdAsync(int id)
    {

        return await _context.Policies.FindAsync(id);
    }

    public async Task<IEnumerable<Policy>> GetAllAsync()
    {
        return await _context.Policies.ToListAsync();
    }

}
