using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLibrary.Exceptions
{
    public class UserNotFoundException(string email) : Exception($"email {email} is not found, Try create account")
    {
    }
}
