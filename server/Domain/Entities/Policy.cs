namespace server.Entities;

public class Policy
{
    public int PolicyId {get; set;}
    public string PolicyNumber {get; set;}
    public DateTime StartedAt {get; set;}
    public DateTime EndsAt {get; set;}
    public decimal AnnualDeductible {get; set;}
    public decimal DeductibleMet {get; set; } 
    public decimal AnnualOutOfPocketMaximum {get; set;}
    public decimal CoinsuranceRate {get; set;}

    public ICollection <Claim> Claims { get; } = new List<Claim>();

    public Policy(string policyNumber, DateTime startedAt, DateTime endsAt, decimal annualDeductible, decimal annualOutOfPocketMaximum, decimal coinsuranceRate)
    {
        PolicyNumber = policyNumber;
        StartedAt = startedAt;
        EndsAt = endsAt;
        AnnualDeductible = annualDeductible;
        AnnualOutOfPocketMaximum = annualOutOfPocketMaximum;
        CoinsuranceRate = coinsuranceRate;
    }
}