namespace server.Services;
using server.Interfaces;
using server.Entities;
using server.Result;
public class PolicyService : IPoliciesService
{
    private readonly IPoliciesRepository _repository;

    public PolicyService(IPoliciesRepository repository)
    {
        _repository = repository;
    }

    public async Task<Policy?> GetById(int id)
    {
        try
        {
            var policy = await _repository.GetByIdAsync(id);
            return policy;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
    }

      public async Task<IEnumerable<Policy?>> GetAll()
    {
        try
        {
            var policies = await _repository.GetAllAsync();
            return policies;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return null;
        }
    }
}