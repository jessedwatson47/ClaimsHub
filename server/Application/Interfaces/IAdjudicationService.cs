using server.Entities;
using server.DTOs;
using server.Result;
namespace server.Interfaces;

public interface IAdjudicationService
{
    Task<AdjudicationResult> Calculate(Scenario scenario);
    Task<AdjudicationResult?> AdjudicateAsync(int id);
}