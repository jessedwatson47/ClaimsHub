export interface Policy {
  policyId: number;
  policyNumber: string;
  startedAt: string;
  endsAt: string;
  annualDeductible: number;
  annualOutOfPocketMaximum: number;
  coinsuranceRate: number;
}
