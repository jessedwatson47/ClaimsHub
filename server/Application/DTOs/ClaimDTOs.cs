using System.ComponentModel.DataAnnotations;

namespace server.DTOs;

public record CreateClaimDto(
    [Required] string firstName, 
    [Required] string lastName, 
    [EmailAddress] string email, 
    [Required] DateTime occurredAt
    );