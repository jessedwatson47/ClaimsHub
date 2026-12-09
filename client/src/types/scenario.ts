export interface ScenarioSummaryDto {
  scenarioId: number;
  scenarioTitle: string;
  scenarioDescription: string;
  policyNumber: string;
  annualDeductible: number;
  deductibleMet: number;
  billedAmount: number;
  allowedAmount: number;
  annualOutOfPocketMaximum: number;
  outOfPocketSpent: number;
}

export interface ScenarioDto {
  scenarioId: number;
  scenarioTitle: string;
  scenarioDescription: string;
  policyNumber: string;
  annualDeductible: number;
  deductibleMet: number;
  billedAmount: number;
  allowedAmount: number;
  annualOutOfPocketMaximum: number;
  outOfPocketSpent: number;
  coinsuranceRate: number;
  firstName: string;
  lastName: string;
  email: string;
  occurredAt: string;
}
