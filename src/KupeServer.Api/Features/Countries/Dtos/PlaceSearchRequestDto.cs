using System.ComponentModel.DataAnnotations;

namespace KupeServer.Api.Features.Countries.Dtos;

public class PlaceSearchRequestDto
{
    [Required(ErrorMessage = "Query is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Query must be between 1 and 100 characters long.")]
    public string Query { get; set; } = string.Empty;

    [StringLength(3, ErrorMessage = "Language code must be 3 characters or less.")]
    public string? Language { get; set; }

    [Range(1, 25, ErrorMessage = "Limit must be between 1 and 25.")]
    public int Limit { get; set; } = 10;

    [Range(0, 200, ErrorMessage = "Offset must be between 0 and 200.")]
    public int Offset { get; set; } = 0;
}