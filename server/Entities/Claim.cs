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

    public Claim(int claimId, string firstName, string lastName, string email, DateTime occurredAt)
    {
        ClaimId = claimId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        OccurredAt = occurredAt;
        CreatedAt = DateTime.UtcNow;
        ModifiedAt = null;
    }
}