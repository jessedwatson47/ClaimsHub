
using server.Interfaces;
using server.Result;
using server.Entities;
namespace server.Services;
public class AdjudicationService : IAdjudicationService
{
    public async Task<AdjudicationResult?> Calculate(Scenario s)
    {
        if (s.OccurredAt > s.Policy.EndsAt || s.OccurredAt < s.Policy.StartedAt)
        {
            return new AdjudicationResult(0, 0, 0, 0, 0, new AdjudicationOutcome(AdjudicationOutcome.Outcomes.OutsideCoveragePeriod, "This claim brings the member to their annual out-of-pocket maximum. The member's responsibility is limited to the remaining amount before that threshold, with the plan covering the remaining eligible costs."));
        }
        var remainingDeductible = Math.Max(0, s.Policy.AnnualDeductible - s.DeductibleMet); // Member's current remainder of their deductible
        var appliedToDeductible = Math.Min(s.AllowedAmount, remainingDeductible); // How much is applied to their deductible, its either the full agreed upon allowed amount, or the remaining deductible.
        var afterDeductible = s.AllowedAmount - appliedToDeductible; // Running total after deductible is subtracted, this is to determine how much the insurer pays.
        var memberCoinsurance = afterDeductible * s.Policy.CoinsuranceRate; // How much the member pays with coinsurance rate (if reached)
        var remainingOutOfPocket = Math.Max(0, s.Policy.AnnualOutOfPocketMaximum - s.OutOfPocketSpent);
        var memberBilledAmount = Math.Min(appliedToDeductible + memberCoinsurance, remainingOutOfPocket); // Total the member is billed.
        var insurerPayment = s.AllowedAmount - memberBilledAmount; // Total the insurer pays.
        // Final values
        var deductibleApplied = Math.Min(appliedToDeductible, memberBilledAmount);
        var finalCoinsurance = memberBilledAmount - deductibleApplied;
        var finalOutOfPocket = s.OutOfPocketSpent + memberBilledAmount;
        var outcome = GenerateOutcome(finalOutOfPocket, s.Policy.AnnualOutOfPocketMaximum, s.DeductibleMet, deductibleApplied, s.Policy.AnnualDeductible, s.OccurredAt, s.Policy.EndsAt, s.Policy.StartedAt); 
        return new AdjudicationResult(memberBilledAmount, insurerPayment, deductibleApplied, finalCoinsurance, finalOutOfPocket, outcome);

    }

    private AdjudicationOutcome GenerateOutcome(decimal finalOutOfPocket, decimal annualOutOfPocketMaximum, decimal deductibleMet, decimal deductibleApplied, decimal annualDeductible, DateTime occuredAt, DateTime endsAt, DateTime startedAt)
    {
        AdjudicationOutcome.Outcomes outcome;
        if (occuredAt > endsAt || occuredAt < startedAt)
        {
            outcome = AdjudicationOutcome.Outcomes.OutsideCoveragePeriod;
        }
        else if (finalOutOfPocket >= annualOutOfPocketMaximum)
        {
            outcome = AdjudicationOutcome.Outcomes.OutOfPocketMaximumReached;
        }
        else if (deductibleMet == annualDeductible)
        {
            outcome = AdjudicationOutcome.Outcomes.DeductibleAlreadyMet;
        }
        else if ((deductibleMet + deductibleApplied) >= annualDeductible)
        {
            outcome = AdjudicationOutcome.Outcomes.DeductibleReached;
        }
        else
        {
            outcome = AdjudicationOutcome.Outcomes.BelowDeductible;
        }
       return new AdjudicationOutcome(outcome, GenerateSummary(outcome));
    }

    private string GenerateSummary(AdjudicationOutcome.Outcomes outcome)
    {
        return outcome switch
        {
            AdjudicationOutcome.Outcomes.OutOfPocketMaximumReached => "This claim brings the member to their annual out-of-pocket maximum. The member's responsibility is limited to the remaining amount before that threshold, with the plan covering the remaining eligible costs.",
            AdjudicationOutcome.Outcomes.BelowDeductible => "The member has not yet satisfied their annual deductible. The full allowed amount is applied towards the deductible, and the member is responsible for the eligible cost of this claim.",
            AdjudicationOutcome.Outcomes.DeductibleReached => "This claim satisfies the member's remaining annual deductible. Any remaining eligible costs are subject to the policy's coinsurance rate, within the out-of-pocket maximum.",
            AdjudicationOutcome.Outcomes.DeductibleAlreadyMet => "The member has already satisfied their annual deductible. Eligible costs are shared between the member and the insurance plan according to the policy's coinsurance rate.",
            AdjudicationOutcome.Outcomes.OutsideCoveragePeriod => "The date of service falls outside the policy's active coverage period. The claim is not eligible for benefits under this policy.",
            _ => throw new ArgumentOutOfRangeException(nameof(outcome))
        };
        
    }
    
}