namespace BancoGuayaquil.Movements.Application.DTOs;

public sealed class MovementQueryRequestDto
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 30;

    public string? FromDate { get; set; }

    public string? ToDate { get; set; }

    public string? Search { get; set; }

    public string? Sort { get; set; } = "date_desc";
}
