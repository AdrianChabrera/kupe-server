namespace KupeServer.Api.Features.Users.Dtos;

public class ProfileStatsDto
{
    public int NumberOfTrips { get; set; }
    public int NumberOfCountries { get; set; }
    public int TotalTravelDays { get; set; }
    public double PercentageOfWorldExplored {get; set; }
}
