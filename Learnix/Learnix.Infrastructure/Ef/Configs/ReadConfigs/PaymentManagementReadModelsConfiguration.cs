using Learnix.Infrastructure.Ef.Models.PaymentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Learnix.Infrastructure.Ef.Configs.ReadConfigs
{
    internal sealed partial class ReadConfiguration : IEntityTypeConfiguration<InvoiceReadModel>
    {
        public void Configure(EntityTypeBuilder<InvoiceReadModel> builder)
        {
            builder.ToTable("Invoices");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount);
            builder.Property(x => x.Date);
            builder.Property(x => x.UserId);
            builder.Property(x => x.CourseId);
            builder.HasOne(x => x.User).WithMany(u => u.Invoices).HasForeignKey(x => x.UserId);
            builder.HasOne(x => x.Course).WithMany(c => c.Invoices).HasForeignKey(x => x.CourseId);
        }
    }
}
