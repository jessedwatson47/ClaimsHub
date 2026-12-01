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
}