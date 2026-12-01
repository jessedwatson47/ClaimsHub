using System.ComponentModel.DataAnnotations;

namespace server.DTOs;

public record ScenarioSummaryDto(
    int ScenarioId,
    string ScenarioTitle,
    string ScenarioDescription,
    string PolicyNumber,
    decimal AnnualDeductible,
    decimal DeductibleMet,
    decimal BilledAmount,
    decimal AllowedAmount,
    decimal AnnualOutOfPocketMaximum,
    decimal OutOfPocketSpent
);

public record ScenarioDto
(
     int ScenarioId,
    string ScenarioTitle,
    string ScenarioDescription,
    string PolicyNumber,
    decimal AnnualDeductible,
    decimal DeductibleMet,
    decimal BilledAmount,
    decimal AllowedAmount,

    // Pre-filled claim form data
    string FirstName,
    string LastName,
    string Email,
    DateTime OccurredAt,
    decimal AnnualOutOfPocketMaximum,
    decimal CoinsuranceRate,
    decimal OutOfPocketSpent
);