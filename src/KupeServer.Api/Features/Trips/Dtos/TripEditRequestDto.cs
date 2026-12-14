using System.ComponentModel.DataAnnotations;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripEditRequestDto : TripCreationRequestDto
{
    public TripDestinationEditRequestDto[]? Destinations { get; set; }
}
