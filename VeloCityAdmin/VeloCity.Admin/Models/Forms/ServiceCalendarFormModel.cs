using System.ComponentModel.DataAnnotations;

namespace VeloCity.Admin.Models.Forms;

public class ServiceCalendarFormModel : IValidatableObject
{
    [Required(ErrorMessage = "Podaj nazwę kalendarza.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public DateOnly ValidFrom { get; set; } =
        DateOnly.FromDateTime(DateTime.Today);

    public DateOnly ValidTo { get; set; } =
        DateOnly.FromDateTime(DateTime.Today);

    public bool Monday { get; set; }
    public bool Tuesday { get; set; }
    public bool Wednesday { get; set; }
    public bool Thursday { get; set; }
    public bool Friday { get; set; }
    public bool Saturday { get; set; }
    public bool Sunday { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (ValidFrom > ValidTo)
        {
            yield return new ValidationResult(
                "Data zakończenia nie może być wcześniejsza " +
                "od daty rozpoczęcia.",
                new[] { nameof(ValidTo) });
        }

        if (!Monday && !Tuesday && !Wednesday &&
            !Thursday && !Friday && !Saturday && !Sunday)
        {
            yield return new ValidationResult(
                "Wybierz przynajmniej jeden dzień tygodnia.");
        }
    }
}