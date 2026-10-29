using System.ComponentModel.DataAnnotations;

namespace server.DTOs;

public record CreateClaimDto(
    [Required] string FirstName, 
    [Required] string LastName, 
    [EmailAddress] string Email, 
    [Required] DateTime OccurredAt,
    [Required] int PolicyId
    );