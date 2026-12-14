using Learnix.Domain.Entities.UserManagement;
using LearnixWithDDD.Shared.Abstraction.Domain;

namespace Learnix.Domain.DomainEvents
{
    public record UserRegisteredEvent(User user) : IDomainEvent
    {
    }
}
