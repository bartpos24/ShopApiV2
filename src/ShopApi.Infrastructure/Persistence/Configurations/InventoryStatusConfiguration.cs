using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopApi.Domain.Inventories;

namespace ShopApi.Infrastructure.Persistence.Configurations;

public sealed class InventoryStatusConfiguration : IEntityTypeConfiguration<InventoryStatus>
{
    public void Configure(EntityTypeBuilder<InventoryStatus> builder)
    {
        builder.ToTable("InventoryStatuses");

        builder.HasKey(status => status.Id);

        builder.Property(status => status.Code).HasMaxLength(10).IsUnicode(false).IsRequired();
        builder.Property(status => status.Name).HasMaxLength(50).IsRequired();
        builder.Property(status => status.IsActive).HasDefaultValue(true);

        builder.HasIndex(status => status.Code).IsUnique();

        // Id zgodne ze starą bazą Shop (ACT = 1, FIN = 2, BRK = 3).
        builder.HasData(
            new InventoryStatus { Id = 1, Code = "ACT", Name = "Aktywna", IsActive = true },
            new InventoryStatus { Id = 2, Code = "FIN", Name = "Zakończona", IsActive = true },
            new InventoryStatus { Id = 3, Code = "BRK", Name = "Przerwana", IsActive = true });
    }
}
