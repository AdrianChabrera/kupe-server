using KupeServer.Api.Features.Users.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KupeServer.Api.Features.Users.Data;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> e)
    {
        e.HasIndex(x => x.Email).IsUnique();
        e.HasIndex(x => x.Username).IsUnique();

        e.HasOne(x => x.Country)
            .WithMany()
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.SetNull);

        e.HasOne(x => x.TravelStyle)
            .WithMany()
            .HasForeignKey(x => x.TravelStyleCode)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class UserLanguageConfiguration : IEntityTypeConfiguration<UserLanguage>
{
    public void Configure(EntityTypeBuilder<UserLanguage> e)
    {
        e.ToTable("user_language");
        e.HasKey(x => new { x.UserId, x.LanguageId });
        e.HasIndex(x => x.LanguageId);

        e.HasOne(x => x.User)
            .WithMany(u => u.Languages)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        e.HasOne(x => x.Language)
            .WithMany()
            .HasForeignKey(x => x.LanguageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TravelStyleConfiguration : IEntityTypeConfiguration<TravelStyle>
{
    public void Configure(EntityTypeBuilder<TravelStyle> e)
    {
        e.ToTable("travel_style");
        e.HasKey(x => x.Code);
        e.Property(x => x.Code).HasMaxLength(50);

        e.HasData(
            new TravelStyle { Code = "adventurer" },
            new TravelStyle { Code = "planner" },
            new TravelStyle { Code = "relaxer" },
            new TravelStyle { Code = "improviser" }
        );
    }
}

public class UserTravelInterestConfiguration : IEntityTypeConfiguration<UserTravelInterest>
{
    public void Configure(EntityTypeBuilder<UserTravelInterest> e)
    {
        e.ToTable("user_travel_interest");
        e.HasKey(x => new { x.UserId, x.TravelInterestCode });
        e.HasIndex(x => x.TravelInterestCode);

        e.HasOne(x => x.User)
            .WithMany(u => u.TravelInterests)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        e.HasOne(x => x.TravelInterest)
            .WithMany()
            .HasForeignKey(x => x.TravelInterestCode)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TravelInterestConfiguration : IEntityTypeConfiguration<TravelInterest>
{
    public void Configure(EntityTypeBuilder<TravelInterest> e)
    {
        e.ToTable("travel_interest");
        e.HasKey(x => x.Code);
        e.Property(x => x.Code).HasMaxLength(50);

        e.HasData(
            new TravelInterest { Code = "food" },
            new TravelInterest { Code = "museums" },
            new TravelInterest { Code = "hiking" },
            new TravelInterest { Code = "traditions" },
            new TravelInterest { Code = "cities" },
            new TravelInterest { Code = "photography" },
            new TravelInterest { Code = "architecture" },
            new TravelInterest { Code = "shops" },
            new TravelInterest { Code = "towns" },
            new TravelInterest { Code = "sports" },
            new TravelInterest { Code = "theme_parks" },
            new TravelInterest { Code = "road_trips" },
            new TravelInterest { Code = "parties" },
            new TravelInterest { Code = "beaches" },
            new TravelInterest { Code = "temples" },
            new TravelInterest { Code = "art" },
            new TravelInterest { Code = "castles" },
            new TravelInterest { Code = "ruins" },
            new TravelInterest { Code = "caves" },
            new TravelInterest { Code = "luxury" },
            new TravelInterest { Code = "festivals" }
        );
    }
}
