using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairPC.Domain.Entity;

namespace RepairPC.DataAccess.Configurations;

internal sealed class RequestConfiguration : IEntityTypeConfiguration<Request>
{
    public void Configure(EntityTypeBuilder<Request> builder)
    {
        builder.ToTable(Constants.TableNames.Request);
        builder.HasKey(x => x.RequestId);
        
        builder.Property(x => x.CreationDate).IsRequired();
        builder.Property(x => x.QuestionBody).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.AnswerBody).IsRequired(false).HasMaxLength(2000);
        
        builder
            .HasOne(x => x.Setup)
            .WithOne()
            .HasForeignKey<Setup>(x => x.SetupId)
            .IsRequired();
    }
}