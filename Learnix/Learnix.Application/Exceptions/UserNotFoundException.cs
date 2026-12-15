using LearnixWithDDD.Shared.Abstraction.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Learnix.Application.Exceptions
{
    public class UserNotFoundException : UserManagementException
    {
        public UserNotFoundException() : base("User Not Found.")
        {
            
        }
    }
}
