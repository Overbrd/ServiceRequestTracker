using System.ComponentModel.DataAnnotations;

namespace ServiceRequestTracker.Models;

public class ServiceRequest
{
  public int Id { get; set; }

  [Required]
  [StringLength(120)]
  public string Title { get; set; } = "";

  [Required]
  [StringLength(1000)]
  public string Description { get; set; } = "";

  [Required]
  [StringLength(100)]
  public string RequestedBy { get; set; } = "";

  [StringLength(100)]
  public string? AssignedTo { get; set; }

  [Required]
  public string Status { get; set; } = "New";

  public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

  public DateTime? ClosedAtUtc { get; set; }
}
