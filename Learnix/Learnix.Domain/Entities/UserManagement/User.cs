using Learnix.Domain.Primitives;
using Learnix.Domain.ValueObjects;

namespace Learnix.Domain.Entities.UserManagement
{
    public class User : BaseEntity
    {
        private UserName _userName;
        private Password _password;
        private Email _email;
        private bool _isConfirmed;
        private LinkedList<UserRole> _userRoles;

        internal User(BaseId id, UserName userName, Password password, Email email, bool isConfirmed) : base(id)
        {
            _userName = userName;
            _password = password;
            _email = email;
            _isConfirmed = isConfirmed;
        }
        public User(BaseId id) : base(id)
        {

        }
    }
}
