using System.ComponentModel.DataAnnotations;

namespace ClientDeck.Core;

public enum ServiceRequestStatus
{
    Submitted,
    [Display(Name = "In progress")]
    InProgress,
    Completed
}

public class ServiceRequest
{
    public int Id { get; set; }
    [MaxLength(200)]
    public required string Title { get; set; }
    [MaxLength(4000)]
    public required string Description { get; set; }
    public ServiceRequestStatus Status { get; set; }
    public required string ClientId { get; set; }
    public DateTime CreatedAt { get; set; }
}
