using System.ComponentModel.DataAnnotations;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripDestinationEditRequestDto : ITripDestinationRequestDto
{
    public Guid? DestinationId { get; set; }

    [Required(ErrorMessage = "PlaceId is required.")]
    public Guid PlaceId { get; set; }

    [Required(ErrorMessage = "StartDate is required.")]
    public DateOnly StartDate { get; set; }

    [Required(ErrorMessage = "EndDate is required.")]
    public DateOnly EndDate { get; set; }
}