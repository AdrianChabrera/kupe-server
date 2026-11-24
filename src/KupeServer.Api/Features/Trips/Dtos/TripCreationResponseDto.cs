using System.ComponentModel.DataAnnotations;
using KupeServer.Api.Features.Trips.Entities;
using KupeServer.Api.Features.Trips.Enums;

namespace KupeServer.Api.Features.Trips.Dtos;

public class TripCreationResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TripVisibility? Visibility { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public TripCreationResponseDto(Trip trip)
    {
        Id = trip.Id;
        Name = trip.Name;
        Description = trip.Description;
        Visibility = trip.Visibility;
        CreatedAt = trip.CreatedAt;
        UpdatedAt = trip.UpdatedAt;
    }
}
