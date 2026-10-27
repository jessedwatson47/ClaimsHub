namespace server.Services;
using server.Interfaces;
using server.Entities;
using server.Result;
public class ClaimsService : IClaimsService
{
    private readonly IClaimsRepository _repository;

    public ClaimsService(IClaimsRepository repository)
    {
        _repository = repository;
    }

    public async Task<Claim?> CreateClaim(Claim claim)
    {
        try
        {
            await _repository.AddAsync(claim);
            return claim;
        }
       catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
        
    }

    public async Task<Claim?> GetById(int id)
    {
        try
        {
            var claim = await _repository.GetByIdAsync(id);
            return claim;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
    }
}