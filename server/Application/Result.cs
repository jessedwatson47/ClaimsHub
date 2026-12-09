namespace server.Result;
public class Result<T>
{
    public enum ResultTypes
    {
        Success,
        Fail,
        Error
    }
    public T? Data {get; set;} = default(T);
    public ResultTypes Status {get; set;}
    public string ErrorMessage {get; set;} = string.Empty;
    public Result(T data, ResultTypes status, string errorMessage)
    {
        Data = data;
        Status = status;
        ErrorMessage = errorMessage;
    }
}

public record AdjudicationResult(decimal MemberPayment, decimal InsurerPayment, decimal AppliedToDeductible, decimal MemberCoinsurance, decimal OutOfPocketSpent, AdjudicationOutcome Outcome);
public class AdjudicationOutcome
{
    public enum Outcomes
    {
        BelowDeductible,
        DeductibleReached,
        DeductibleAlreadyMet,
        OutOfPocketMaximumReached,
        OutsideCoveragePeriod,
        NoEligibleCosts
    }
    public Outcomes Outcome { get; set; }
    public string Summary { get; set; }= string.Empty;

    public AdjudicationOutcome(Outcomes outcome, string summary)
    {
        Outcome = outcome;
        Summary = summary;
    }

}