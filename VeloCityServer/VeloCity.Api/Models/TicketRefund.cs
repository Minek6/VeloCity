namespace VeloCity.Api.Models;

public class TicketRefund
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public int TripId { get; set; }

    public decimal Amount { get; set; }

    public decimal BalanceBefore { get; set; }

    public decimal BalanceAfter { get; set; }

    public DateTime RefundedAt { get; set; }
        = DateTime.UtcNow;

    public virtual Ticket Ticket { get; set; }
        = null!;

    public virtual Trip Trip { get; set; }
        = null!;
}