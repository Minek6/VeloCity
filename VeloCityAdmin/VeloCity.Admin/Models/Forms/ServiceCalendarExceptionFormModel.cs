using System.ComponentModel.DataAnnotations;

namespace VeloCity.Admin.Models.Forms;

public class ServiceCalendarExceptionFormModel
{
    [Required]
    public DateOnly Date { get; set; } =
        DateOnly.FromDateTime(DateTime.Today);

    public bool IsAdded { get; set; } = false;
}