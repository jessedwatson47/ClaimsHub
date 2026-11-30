
using server.Interfaces;
using server.Result;

namespace server.Entities;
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
        var finalDeductible = Math.Min(appliedToDeductible, memberBilledAmount);
        var finalCoinsurance = memberBilledAmount - finalDeductible;

        return new AdjudicationResult(memberBilledAmount, insurerPayment, finalDeductible, finalCoinsurance);

    }
    
}