using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopApi.Domain.Products;

namespace ShopApi.Infrastructure.Persistence.Configurations;

public sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");

        builder.HasKey(unit => unit.Id);

        builder.Property(unit => unit.Code).HasMaxLength(10).IsUnicode(false).IsRequired();
        builder.Property(unit => unit.Name).HasMaxLength(50).IsRequired();
        builder.Property(unit => unit.IsActive).HasDefaultValue(true);

        builder.HasIndex(unit => unit.Code).IsUnique();

        // Id zgodne ze starą bazą Shop (szt = 1, kg = 2), żeby migracja danych nie wymagała tłumaczenia kluczy.
        builder.HasData(
            new Unit { Id = 1, Code = "szt", Name = "szt", IsActive = true },
            new Unit { Id = 2, Code = "kg", Name = "kg", IsActive = true });
    }
}
