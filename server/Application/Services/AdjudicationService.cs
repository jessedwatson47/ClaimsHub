
using server.Interfaces;
using server.Result;
using server.Entities;
namespace server.Services;
public class AdjudicationService : IAdjudicationService
{
    public async Task<AdjudicationResult?> Calculate(Scenario s)
    {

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
        var summary = GenerateSummary(finalOutOfPocket, s.Policy.AnnualOutOfPocketMaximum, remainingDeductible, deductibleApplied, s.Policy.AnnualDeductible); 
        return new AdjudicationResult(memberBilledAmount, insurerPayment, deductibleApplied, finalCoinsurance, finalOutOfPocket, summary);

    }

    private string GenerateSummary(decimal finalOutOfPocket, decimal annualOutOfPocketMaximum, decimal remainingDeductible, decimal deductibleApplied, decimal annualDeductible)
    {
        if (finalOutOfPocket >= annualOutOfPocketMaximum)
        {
            return "Plan covers remaining eligible costs";
        }
        else if ((remainingDeductible + deductibleApplied) < annualDeductible)
        {
            return "Member pays towards deductible";
        }
        else if ((remainingDeductible + deductibleApplied) == annualDeductible)
        {
            if (remainingDeductible < annualDeductible)
            {
                return "Member pays towards deductible, hits limit and coinsurance rate applies where applicable.";
            }
            else
            {
                return "Coinsurance applies where applicable.";
            }
        }
        return "For more information on your claim, contact us!";
    }
    
}