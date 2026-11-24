using System.ComponentModel.DataAnnotations;

namespace VeloCity.Admin.Models.Forms;

public class RouteFormModel
{
    [Required(ErrorMessage = "Podaj nazwę wariantu.")]
    [StringLength(150,
        ErrorMessage = "Nazwa może zawierać maksymalnie 150 znaków.")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 1,
        ErrorMessage = "Wybierz prawidłowy kierunek.")]
    public int Direction { get; set; }
}