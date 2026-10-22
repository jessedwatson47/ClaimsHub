using System.ComponentModel.DataAnnotations;

namespace server.DTOs;

public record CreateClaimDto(
    [property: Required] string firstName, 
    [property: Required] string lastName, 
    [property: EmailAddress] string email, 
    [property: Required] DateTime occuredAt
    );