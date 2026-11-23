namespace VeloCity.Admin.Models.Dto;

public class RouteDetailsDto
{
    public int Id { get; set; }
    public int LineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Direction { get; set; }
    public int? ExternalVariantId { get; set; }
    public bool IsActive { get; set; }
    public List<RouteStopDto> Stops { get; set; } = new();
}

public class RouteStopDto
{
    public int Id { get; set; }
    public int StopId { get; set; }
    public string StopName { get; set; } = string.Empty;
    public int Sequence { get; set; }
}
