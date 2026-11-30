using Microsoft.EntityFrameworkCore;
using server.Entities;
using server.Interfaces;

namespace server.Repositories;
public class ScenarioRepository : IScenariosRepository
{
    private readonly AppDbContext _context;

    public ScenarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Scenario?> GetByIdAsync(int id)
    {

        return await _context.Scenarios.Include(s => s.Policy).FirstOrDefaultAsync(s => s.ScenarioId == id);
    }

    public async Task<IEnumerable<Scenario>> GetAllAsync()
    {
        return await _context.Scenarios.Include(s => s.Policy).ToListAsync();
    }

}
