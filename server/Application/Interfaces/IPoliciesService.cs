using server.Entities;
namespace server.Interfaces;

public interface IPoliciesService
{
    Task<Policy?> GetById(int id);
    Task<IEnumerable<Policy?>> GetAll();
}