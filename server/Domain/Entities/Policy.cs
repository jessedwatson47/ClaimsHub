namespace server.Entities;

public class Policy
{
    public int PolicyId {get; set;}
    public string PolicyNumber {get; set;}
    public DateTime StartedAt {get; set;}
    public DateTime EndsAt {get; set;}
    public decimal AnnualDeductible {get; set;}
    public decimal AnnualOutOfPocketMaximum {get; set;}
    public decimal CoinsuranceRate {get; set
    {
        if (value < 0 || value > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Coinsurance rate must be between 0 and 1");
            }
        field = value;
    }}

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