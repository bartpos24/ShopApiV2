using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopApi.Domain.Inventories;

namespace ShopApi.Infrastructure.Persistence.Configurations;

public sealed class InventoryTypeConfiguration : IEntityTypeConfiguration<InventoryType>
{
    public void Configure(EntityTypeBuilder<InventoryType> builder)
    {
        builder.ToTable("InventoryTypes");

        builder.HasKey(type => type.Id);

        builder.Property(type => type.Code).HasMaxLength(10).IsUnicode(false).IsRequired();
        builder.Property(type => type.Name).HasMaxLength(50).IsRequired();
        builder.Property(type => type.IsActive).HasDefaultValue(true);

        builder.HasIndex(type => type.Code).IsUnique();

        builder.HasData(
            new InventoryType { Id = 1, Code = "FULL", Name = "Całościowa", IsActive = true },
            new InventoryType { Id = 2, Code = "PART", Name = "Częściowa", IsActive = true });
    }
}
