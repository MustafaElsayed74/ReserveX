using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelPlatform.Domain.Entities;

namespace TravelPlatform.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Name).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
        builder.Property(u => u.PasswordHash).HasMaxLength(512);
        builder.Property(u => u.Phone).HasMaxLength(20);
        builder.Property(u => u.Location).HasMaxLength(200);
        builder.Property(u => u.ProfilePictureUrl).HasMaxLength(500);
        builder.Property(u => u.RefreshToken).HasMaxLength(512);

        builder.HasIndex(u => u.Email).IsUnique();

        builder.HasMany(u => u.OtpCodes).WithOne(o => o.User).HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(u => u.SocialIdentities).WithOne(s => s.User).HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(u => u.Bookings).WithOne(b => b.User).HasForeignKey(b => b.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(u => u.Reviews).WithOne(r => r.User).HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(u => u.Favorites).WithOne(f => f.User).HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
{
    public void Configure(EntityTypeBuilder<OtpCode> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Code).HasMaxLength(6).IsRequired();
        builder.HasIndex(o => new { o.UserId, o.Purpose, o.IsUsed });
    }
}

public class SocialIdentityConfiguration : IEntityTypeConfiguration<SocialIdentity>
{
    public void Configure(EntityTypeBuilder<SocialIdentity> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Provider).HasMaxLength(50).IsRequired();
        builder.Property(s => s.ProviderUserId).HasMaxLength(256).IsRequired();
        builder.Property(s => s.Email).HasMaxLength(256).IsRequired();

        builder.HasIndex(s => new { s.Provider, s.ProviderUserId }).IsUnique();
        builder.HasIndex(s => new { s.UserId, s.Provider }).IsUnique();
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Key).HasMaxLength(50).IsRequired();
        builder.Property(c => c.Title).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.ImageUrl).HasMaxLength(500);

        builder.HasIndex(c => c.Key).IsUnique();

        // Seed the 4 fixed categories
        builder.HasData(
            new Category { Id = 1, Key = "tours", Title = "Tours", Description = "Discover amazing tours and experiences around the world" },
            new Category { Id = 2, Key = "flights", Title = "Flights", Description = "Find and book flights to your destination" },
            new Category { Id = 3, Key = "cars", Title = "Cars", Description = "Rent cars for your travel needs" },
            new Category { Id = 4, Key = "hotels", Title = "Hotels", Description = "Book hotels and accommodations worldwide" }
        );
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.EntityType).HasMaxLength(100).IsRequired();
        builder.Property(a => a.Reason).HasMaxLength(500);
        builder.Property(a => a.IpAddress).HasMaxLength(45);

        builder.HasIndex(a => new { a.EntityType, a.EntityId });
        builder.HasIndex(a => a.UserId);

        builder.HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.TotalPrice).HasPrecision(18, 2);
        builder.Property(b => b.Currency).HasMaxLength(3).IsRequired();
        builder.Property(b => b.CustomerNotes).HasMaxLength(1000);
        builder.Property(b => b.CancellationReason).HasMaxLength(500);
        builder.Property(b => b.CouponCode).HasMaxLength(50);
        builder.Property(b => b.DiscountAmount).HasPrecision(18, 2);

        builder.HasIndex(b => new { b.UserId, b.Status });
        builder.HasIndex(b => new { b.Category, b.ItemId });

        builder.HasOne(b => b.BookingDetail).WithOne(d => d.Booking).HasForeignKey<BookingDetail>(d => d.BookingId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(b => b.Payments).WithOne(p => p.Booking).HasForeignKey(p => p.BookingId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class BookingDetailConfiguration : IEntityTypeConfiguration<BookingDetail>
{
    public void Configure(EntityTypeBuilder<BookingDetail> builder)
    {
        builder.HasKey(d => d.Id);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.Currency).HasMaxLength(3).IsRequired();
        builder.Property(p => p.Gateway).HasMaxLength(50).IsRequired();
        builder.Property(p => p.TransactionId).HasMaxLength(256);

        builder.HasIndex(p => p.TransactionId);
    }
}

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Title).HasMaxLength(200);
        builder.Property(r => r.Body).HasMaxLength(2000);

        builder.HasIndex(r => new { r.Category, r.ItemId });
        builder.HasIndex(r => r.UserId);
    }
}

public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.HasKey(f => f.Id);
        builder.HasIndex(f => new { f.UserId, f.Category, f.ItemId }).IsUnique();
    }
}

// ──────────── Tour Configurations ────────────

public class TourConfiguration : IEntityTypeConfiguration<Tour>
{
    public void Configure(EntityTypeBuilder<Tour> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Title).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Slug).HasMaxLength(250).IsRequired();
        builder.Property(t => t.Summary).HasMaxLength(500).IsRequired();
        builder.Property(t => t.FullDescription).HasMaxLength(5000).IsRequired();
        builder.Property(t => t.MainImageUrl).HasMaxLength(500);
        builder.Property(t => t.Duration).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Location).HasMaxLength(200).IsRequired();
        builder.Property(t => t.Latitude).HasPrecision(10, 7);
        builder.Property(t => t.Longitude).HasPrecision(10, 7);
        builder.Property(t => t.Languages).HasMaxLength(500);
        builder.Property(t => t.CancellationPolicy).HasMaxLength(1000);
        builder.Property(t => t.MeetingPoint).HasMaxLength(500);
        builder.Property(t => t.ProviderInfo).HasMaxLength(500);
        builder.Property(t => t.AverageRating).HasPrecision(3, 2);

        builder.HasIndex(t => t.Slug).IsUnique();
        builder.HasIndex(t => t.IsPublished);
        builder.HasIndex(t => t.IsRecommended);
        builder.HasIndex(t => t.Location);
        builder.HasIndex(t => new { t.IsPublished, t.IsRecommended });

        builder.HasOne(t => t.CreatedBy).WithMany().HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.UpdatedBy).WithMany().HasForeignKey(t => t.UpdatedById).OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(t => t.Schedules).WithOne(s => s.Tour).HasForeignKey(s => s.TourId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Images).WithOne(i => i.Tour).HasForeignKey(i => i.TourId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.PriceTiers).WithOne(p => p.Tour).HasForeignKey(p => p.TourId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class TourScheduleConfiguration : IEntityTypeConfiguration<TourSchedule>
{
    public void Configure(EntityTypeBuilder<TourSchedule> builder)
    {
        builder.HasKey(s => s.Id);
        builder.HasIndex(s => new { s.TourId, s.StartDate });
        builder.HasOne(s => s.PriceTier).WithMany(p => p.Schedules).HasForeignKey(s => s.PriceTierId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class TourPriceTierConfiguration : IEntityTypeConfiguration<TourPriceTier>
{
    public void Configure(EntityTypeBuilder<TourPriceTier> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.AdultPrice).HasPrecision(18, 2);
        builder.Property(p => p.ChildPrice).HasPrecision(18, 2);
        builder.Property(p => p.InfantPrice).HasPrecision(18, 2);
        builder.Property(p => p.Currency).HasMaxLength(3).IsRequired();
        builder.HasIndex(p => p.TourId);
    }
}

public class TourImageConfiguration : IEntityTypeConfiguration<TourImage>
{
    public void Configure(EntityTypeBuilder<TourImage> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Url).HasMaxLength(500).IsRequired();
        builder.Property(i => i.Caption).HasMaxLength(200);
        builder.HasIndex(i => new { i.TourId, i.SortOrder });
    }
}
