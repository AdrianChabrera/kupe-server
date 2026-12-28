namespace KupeServer.Api.Features.Trips.Dtos;

public record VisitedStampData(
    Guid DestinationId, Guid PlaceId, string CountryIso2, 
    string PlaceName, DateOnly StartDate, DateOnly EndDate);
