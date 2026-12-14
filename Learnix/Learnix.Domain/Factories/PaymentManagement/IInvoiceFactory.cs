using Learnix.Domain.Entities.PaymentManagement;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Factories.PaymentManagement
{
    public interface IInvoiceFactory
    {
        Invoice Create(BaseId id, Amount amount, DateTime date, BaseId userId, BaseId courseId);
    }
}
