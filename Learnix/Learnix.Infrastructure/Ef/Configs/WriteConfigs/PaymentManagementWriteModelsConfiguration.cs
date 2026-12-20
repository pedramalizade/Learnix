using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.Entities.PaymentManagement;
using Learnix.Domain.Entities.UserManagement;
using Learnix.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Learnix.Infrastructure.Ef.Configs.WriteConfigs
{
    internal sealed partial class WriteConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            var amountConverter = new ValueConverter<Amount, decimal>(a => a.Value, a => new Amount(a));

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id).HasConversion(idConverter);
            builder.Property(typeof(Amount), "_amount").HasConversion(amountConverter).HasColumnName("Amount");
            builder.Property(typeof(DateTime), "_date").HasColumnName("Date");
            builder.Property("_userId").HasConversion(idConverter).HasColumnName("UserId");
            builder.Property("_courseId").HasConversion(idConverter).HasColumnName("CourseId");

            builder.HasOne<User>().WithMany().HasForeignKey("_userId");
            builder.HasOne<Course>().WithMany().HasForeignKey("_courseId");

            builder.ToTable("Invoices");
        }
    }
}
