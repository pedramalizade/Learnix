using Learnix.Domain.Entities.CourseManagenemt;
using Learnix.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Learnix.Infrastructure.Ef.Configs.WriteConfigs
{
    internal sealed partial class WriteConfiguration : IEntityTypeConfiguration<Course>, IEntityTypeConfiguration<CourseCatalog>,
        IEntityTypeConfiguration<CourseAttendee>, IEntityTypeConfiguration<Lesson>, IEntityTypeConfiguration<Instructor>
    {
        private ValueConverter idConverter = new ValueConverter<BaseId, Guid>(id => id.Value, id=> new BaseId(id));
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasConversion(idConverter);
        }

        public void Configure(EntityTypeBuilder<CourseCatalog> builder)
        {
            throw new NotImplementedException();
        }

        public void Configure(EntityTypeBuilder<CourseAttendee> builder)
        {
            throw new NotImplementedException();
        }

        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            throw new NotImplementedException();
        }

        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            throw new NotImplementedException();
        }
    }
}
