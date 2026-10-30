namespace KupeServer.Api.Features.Users.Entities;

public class UserTravelInterest
{
    public Guid UserId { get; set; }
    public string TravelInterestCode { get; set; } = null!;

    public User User { get; set; } = null!;
    public TravelInterest TravelInterest { get; set; } = null!;
}