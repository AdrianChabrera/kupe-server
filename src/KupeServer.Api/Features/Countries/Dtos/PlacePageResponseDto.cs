namespace KupeServer.Api.Features.Countries.Dtos;

public record PlacePageResponseDto(
    List<PlaceSummaryResponseDto> Items,
    bool HasMore);