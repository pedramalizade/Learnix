using Learnix.Domain.Entities.PaymentManagement;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.PaymentManagement
{
    public class InvoiceFactory : IInvoiceFactory
    {
        public Invoice Create(BaseId id, Amount amount, DateTime date, BaseId userId, BaseId courseId)
        {
            return new Invoice(id, amount, date, userId, courseId);
        }
    }
}
