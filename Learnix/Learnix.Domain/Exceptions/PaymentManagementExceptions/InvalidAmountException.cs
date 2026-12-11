using LearnixWithDDD.Shared.Abstraction.Exceptions;

namespace Learnix.Domain.Exceptions.PaymentManagementExceptions
{
    internal class InvalidAmountException : PaymentManagementException
    {
        public InvalidAmountException() : base("Amount Can Not Be Negetive.")
        {

        }
    }
}
