using BazzarOn.Domain.Entities;
using BazzarOn.Domain.ValueObjects;
using BazzarOn.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazzarOn.Infrastructure.Persistence.Configurations;

public  class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Username)
            .HasConversion(x => x.Value, x => new Username(x))
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(x => x.Username).IsUnique();

        builder.Property(x => x.UserRole)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .HasDefaultValue(false);

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.HasOne<AppUserIdentity>()
            .WithOne()
            .HasForeignKey<User>(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}