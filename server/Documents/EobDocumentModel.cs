using server.Result;

public class EobModel
{
    public string EobId { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; }
    public DateTime ServiceDate { get; set; }
    public Member Member { get; set; } = new Member();
    public required AdjudicationOutcome Outcome { get; set; }
    public decimal BilledAmount { get; set; }
    public decimal AllowedAmount { get; set; }
    public decimal AppliedToDeductible { get; set; }
    public decimal DeductibleMet { get; set; }
    public decimal AnnualDeductible { get; set; }
    public decimal Coinsurance { get; set; }
    public decimal MemberResponsibility { get; set; }
    public decimal PlanPays { get; set; }
    public decimal OutOfPocketSpent { get; set; }
    public decimal AnnualOutOfPocketMaximum { get; set; }
    public string Summary { get; set; } = string.Empty;
}

public class Member
{
    public string Name { get; set; } = "John Doe";
    public string Email { get; set; } = "123@example.com";

}