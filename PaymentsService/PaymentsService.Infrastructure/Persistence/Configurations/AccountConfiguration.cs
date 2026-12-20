using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentsService.Models;

namespace PaymentsService.Infrastructure.Persistence.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(account => account.Id);

        builder.Property(account => account.Id).ValueGeneratedNever();

        builder.Property(account => account.UserId).IsRequired();

        builder.HasIndex(account => account.UserId).IsUnique();

        builder.Property(account => account.Balance).HasPrecision(18, 2).IsRequired();

        builder.ToTable(table => table.HasCheckConstraint("CK_Accounts_Balance_NonNegative", "\"Balance\" >= 0"));

        builder.Property(account => account.CreatedAt).IsRequired();
    }
}
