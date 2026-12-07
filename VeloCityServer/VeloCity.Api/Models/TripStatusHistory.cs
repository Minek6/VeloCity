using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Models;

public class TripStatusHistory
{
    public int Id { get; set; }

    public int TripId { get; set; }

    public TripStatus? PreviousStatus { get; set; }

    public TripStatus NewStatus { get; set; }

    public int? ChangedByUserId { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public string? Reason { get; set; }

    public virtual Trip Trip { get; set; } = null!;

    public virtual User? ChangedByUser { get; set; }
}