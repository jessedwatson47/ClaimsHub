export interface AdjudicationResultDto {
  memberPayment: number;
  insurerPayment: number;
  appliedToDeductible: number;
  memberCoinsurance: number;
  outOfPocketSpent: number;
  outcome: AdjudicationOutcome;
}

interface AdjudicationOutcome {
  outcome: "BelowDeductible" | "DeductibleReached" | "DeductibleAlreadyMet" | "OutOfPocketMaximumReached" | "OutsideCoveragePeriod" | "NoEligibleCosts";
  summary: string;
}
