using Learnix.Application.Models.CourseManagement;
using Learnix.Application.Models.PaymentManagement;

namespace Learnix.Application.Models.UserManagement
{
    public class UserReadModel : BaseReadModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public bool IsConfirmed { get; set; }
        public IReadOnlyList<CourseAttendeeReadModel> CourseAttendees{ get; set; }
        public IReadOnlyList<UserRoleReadModel> UserRoles { get; set; }
        public IReadOnlyList<InvoiceReadModel> Invoices{ get; set; }
    }
}
