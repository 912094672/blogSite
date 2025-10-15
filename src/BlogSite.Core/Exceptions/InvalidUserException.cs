using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Core.Exceptions
{
    public class InvalidUserException : Exception
    {
        public InvalidUserException() : base("Invalid User!") { }
    }
}
