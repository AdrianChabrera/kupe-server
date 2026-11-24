using System.ComponentModel.DataAnnotations;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripDestinationAdditionRequestDto
{
    [Required(ErrorMessage = "TripId is required.")]
    public Guid TripId { get; set; }

    [Required(ErrorMessage = "PlaceId is required.")]
    public Guid PlaceId { get; set; }

    [Required(ErrorMessage = "StartDate is required.")]
    public DateOnly StartDate { get; set; }

    [Required(ErrorMessage = "EndDate is required.")]
    public DateOnly EndDate { get; set; }
}
