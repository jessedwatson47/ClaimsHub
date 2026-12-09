using server.DTOs;
using server.Entities;
namespace server.Mappers;

static class ScenarioMapper
{
    public static ScenarioSummaryDto ToSummary(Scenario scenario)
    {
        return new ScenarioSummaryDto(
            scenario.ScenarioId,
            scenario.ScenarioTitle,
            scenario.ScenarioDescription,
            scenario.Policy.PolicyNumber,
            scenario.Policy.AnnualDeductible,
            scenario.DeductibleMet,
            scenario.BilledAmount,
            scenario.AllowedAmount,
            scenario.Policy.AnnualOutOfPocketMaximum,
            scenario.OutOfPocketSpent
        );
    }

    public static ScenarioDto ToScenario(Scenario scenario)
    {
        return new ScenarioDto(
            scenario.ScenarioId,
            scenario.ScenarioTitle,
            scenario.ScenarioDescription,
            scenario.Policy.PolicyNumber,
            scenario.Policy.AnnualDeductible,
            scenario.DeductibleMet,
            scenario.BilledAmount,
            scenario.AllowedAmount,
            scenario.Policy.AnnualOutOfPocketMaximum,
            scenario.OutOfPocketSpent,
            scenario.Policy.CoinsuranceRate,
            scenario.FirstName,
            scenario.LastName,
            scenario.Email,
            scenario.OccurredAt
        );
    }
}