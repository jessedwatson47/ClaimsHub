namespace server.Entities;
public class Claim
{
    public int ClaimId {get; set;}
    public string FirstName {get; set; } = string.Empty;
    public string LastName {get; set; } = string.Empty;
    public string Email {get; set; } = string.Empty;
    public DateTime OccurredAt {get; set; }
    public DateTime? ModifiedAt {get; set; }
    public DateTime CreatedAt {get; set; }
    public decimal BilledAmount {get; set;}
    public decimal AllowedAmount {get; set;}

    public Policy Policy {get; set;} = null!;
    public int PolicyId {get; set;}

    public Claim(string firstName, string lastName, string email, DateTime occurredAt, int policyId)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        OccurredAt = occurredAt;
        CreatedAt = DateTime.UtcNow;
        ModifiedAt = null;
        PolicyId = policyId;
    }
}