namespace VeloCity.Admin.Models.Dto;

public record TicketQrPreviewDto(
    int TicketId,
    string ImageBase64,
    DateTimeOffset ExpiresAt
);