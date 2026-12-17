using System.ComponentModel.DataAnnotations;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripEditCreateRequestDto
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(255, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 255 characters long.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description must be less than 1000 characters long.")]
    public string? Description { get; set; }

    [EnumDataType(typeof(TripVisibility), ErrorMessage = "Visibility is not valid.")]
    public TripVisibility? Visibility { get; set; }
    public TripDestinationEditRequestDto[]? Destinations { get; set; }
}
