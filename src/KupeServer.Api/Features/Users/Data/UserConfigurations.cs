using KupeServer.Api.Features.Users.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KupeServer.Api.Features.Users.Data;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Username).IsUnique();
        builder.Property(x => x.Bio).HasMaxLength(256);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");

        builder.HasOne(x => x.Country)
            .WithMany()
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.TravelStyle)
            .WithMany()
            .HasForeignKey(x => x.TravelStyleCode)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class UserLanguageConfiguration : IEntityTypeConfiguration<UserLanguage>
{
    public void Configure(EntityTypeBuilder<UserLanguage> builder)
    {
        builder.ToTable("user_language");
        builder.HasKey(x => new { x.UserId, x.LanguageId });
        builder.HasIndex(x => x.LanguageId);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Languages)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Language)
            .WithMany()
            .HasForeignKey(x => x.LanguageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TravelStyleConfiguration : IEntityTypeConfiguration<TravelStyle>
{
    public void Configure(EntityTypeBuilder<TravelStyle> builder)
    {
        builder.ToTable("travel_style");
        builder.HasKey(x => x.Code);
        builder.Property(x => x.Code).HasMaxLength(50);

        builder.HasData(
            new TravelStyle { Code = "adventurer" },
            new TravelStyle { Code = "planner" },
            new TravelStyle { Code = "relaxer" },
            new TravelStyle { Code = "improviser" }
        );
    }
}

public class UserTravelInterestConfiguration : IEntityTypeConfiguration<UserTravelInterest>
{
    public void Configure(EntityTypeBuilder<UserTravelInterest> builder)
    {
        builder.ToTable("user_travel_interest");
        builder.HasKey(x => new { x.UserId, x.TravelInterestCode });
        builder.HasIndex(x => x.TravelInterestCode);

        builder.HasOne(x => x.User)
            .WithMany(u => u.TravelInterests)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.TravelInterest)
            .WithMany()
            .HasForeignKey(x => x.TravelInterestCode)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TravelInterestConfiguration : IEntityTypeConfiguration<TravelInterest>
{
    public void Configure(EntityTypeBuilder<TravelInterest> builder)
    {
        builder.ToTable("travel_interest");
        builder.HasKey(x => x.Code);
        builder.Property(x => x.Code).HasMaxLength(50);

        builder.HasData(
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
