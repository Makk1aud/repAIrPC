using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairPC.Domain.Entity;

namespace RepairPC.DataAccess.Configurations;

internal sealed class SetupConfiguration : IEntityTypeConfiguration<Setup>
{
    public void Configure(EntityTypeBuilder<Setup> builder)
    {
        builder.ToTable(Constants.TableNames.Setup);

        builder.HasKey(x => x.SetupId);
        builder.Property(x => x.CpuName).HasMaxLength(128).IsRequired();
        builder.Property(x => x.GpuName).HasMaxLength(128).IsRequired();
    }
}