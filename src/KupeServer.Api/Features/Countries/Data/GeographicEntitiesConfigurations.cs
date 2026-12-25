using KupeServer.Api.Features.Countries.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KupeServer.Api.Features.Countries.Data;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("country");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        builder.Property(x => x.Iso2).HasMaxLength(2).IsFixedLength().IsRequired();
        builder.HasIndex(x => x.Iso2).IsUnique();
        builder.Property(x => x.Iso3).HasMaxLength(3).IsFixedLength().IsRequired();
        builder.Property(x => x.Name).IsRequired();
        builder.Property(x => x.Continent).HasMaxLength(2).IsFixedLength();
        builder.Property(x => x.CurrencyCode).HasMaxLength(3).IsFixedLength();
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
        builder.HasIndex(x => x.GeonameId).IsUnique();

        builder.HasOne(x => x.CapitalPlace)
            .WithOne()
            .HasForeignKey<Country>(x => x.CapitalPlaceId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.ToTable("place");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        builder.HasIndex(x => x.GeonameId).IsUnique();
        builder.Property(x => x.Name).IsRequired();
        builder.Property(x => x.AsciiName).IsRequired();
        builder.Property(x => x.Admin1Code).HasColumnName("admin1_code").HasMaxLength(20);
        builder.Property(x => x.FeatureCode).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Population).HasDefaultValue(0L);
        builder.Property(x => x.WikidataId).HasMaxLength(20);
        builder.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");

        builder.HasIndex(x => new { x.CountryId, x.Population }).IsDescending(false, true);
        builder.HasIndex(x => x.Admin1Code);
        builder.HasIndex(x => new { x.Lat, x.Lon });
        builder.HasIndex(x => x.Name).HasMethod("gin").HasOperators("gin_trgm_ops");
        builder.HasIndex(x => x.AsciiName).HasMethod("gin").HasOperators("gin_trgm_ops");

        builder.HasOne(x => x.Country)
            .WithMany(c => c.Places)
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PlaceNameConfiguration : IEntityTypeConfiguration<PlaceName>
{
    public void Configure(EntityTypeBuilder<PlaceName> builder)
    {
        builder.ToTable("place_name");
        builder.HasKey(x => new { x.PlaceId, x.Language, x.Name });
        builder.Property(x => x.Language).HasMaxLength(3);
        builder.HasIndex(x => x.Language);
        builder.HasIndex(x => x.Name).HasMethod("gin").HasOperators("gin_trgm_ops");

        builder.HasOne(x => x.Place)
            .WithMany(p => p.Names)
            .HasForeignKey(x => x.PlaceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> builder)
    {
        builder.ToTable("language");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
        builder.Property(x => x.Code).HasMaxLength(3).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public class CountryLanguageConfiguration : IEntityTypeConfiguration<CountryLanguage>
{
    public void Configure(EntityTypeBuilder<CountryLanguage> builder)
    {
        builder.ToTable("country_language");
        builder.HasKey(x => new { x.CountryId, x.LanguageId });
        builder.HasIndex(x => x.LanguageId);

        builder.HasOne(x => x.Country)
            .WithMany(c => c.Languages)
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Language)
            .WithMany(l => l.Countries)
            .HasForeignKey(x => x.LanguageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}