namespace VeloCity.Admin.Models.Dto;

public class RouteDto
{
    public int Id { get; set; }
    public int LineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Direction { get; set; }
    public int? ExternalVariantId { get; set; }
    public bool IsActive { get; set; }
    public int StopsCount { get; set; }
}
