using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopApi.Domain.Inventories;

namespace ShopApi.Infrastructure.Persistence.Configurations;

public sealed class InventoryExecutionMethodConfiguration : IEntityTypeConfiguration<InventoryExecutionMethod>
{
    public void Configure(EntityTypeBuilder<InventoryExecutionMethod> builder)
    {
        builder.ToTable("InventoryExecutionMethods");

        builder.HasKey(method => method.Id);

        builder.Property(method => method.Code).HasMaxLength(10).IsUnicode(false).IsRequired();
        builder.Property(method => method.Name).HasMaxLength(100).IsRequired();
        builder.Property(method => method.IsActive).HasDefaultValue(true);

        builder.HasIndex(method => method.Code).IsUnique();

        builder.HasData(
            new InventoryExecutionMethod { Id = 1, Code = "STOCK", Name = "Spis z natury", IsActive = true });
    }
}
