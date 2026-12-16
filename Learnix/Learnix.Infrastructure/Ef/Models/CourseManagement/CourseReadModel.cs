using Learnix.Infrastructure.Ef.Models.PaymentManagement;

namespace Learnix.Infrastructure.Ef.Models.CourseManagement
{
    public class CourseReadModel : BaseReadModel
    {
        public string Title { get; set; }
        public string Desctiption { get; set; }
        public bool IsFree { get; set; }
        public Decimal Price { get; set; }
        public Guid InstructorId { get; set; }

        public InstructorReadModel Instructor { get; set; }
        public IReadOnlyList<CourseAttendeeReadModel> CourseAttendees { get; set; }
        public IReadOnlyList<CourseCatalogReadModel> CourseCatalogs { get; set; }
        public IReadOnlyList<InvoiceReadModel> Invoices { get; set; }
    }
}
