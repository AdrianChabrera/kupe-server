using System.ComponentModel.DataAnnotations;

namespace KupeServer.Api.Features.Trips.Dtos;

public interface ITripDestinationRequestDto
{
    public Guid PlaceId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }
}