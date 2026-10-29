namespace server.Entities;

public class Scenario
{
    public int ScenarioId {get; set;}
    public string ScenarioTitle {get; set;}
    public string ScenarioDescription {get; set;}
    public string FirstName {get; set;}
    public string LastName {get; set;}
    public string Email {get; set;}
    public DateTime OccurredAt {get; set;}
    public decimal BilledAmount {get; set;}
    public decimal AllowedAmount {get; set;}
    public decimal DeductibleMet {get; set;}
    public decimal OutOfPocketSpent {get; set;}
    public int PolicyId {get; set;}
    public Policy Policy {get; set;} = null!;

    public Scenario(string scenarioTitle, string scenarioDescription, string firstName, string lastName, string email, DateTime occurredAt, decimal billedAmount, decimal allowedAmount, decimal deductibleMet, decimal outOfPocketSpent, int policyId)
    {
        ScenarioTitle = scenarioTitle;
        ScenarioDescription = scenarioDescription;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        OccurredAt = occurredAt;
        BilledAmount = billedAmount;
        AllowedAmount = allowedAmount;
        DeductibleMet = deductibleMet;
        OutOfPocketSpent = outOfPocketSpent;
        PolicyId = policyId;
    }
}