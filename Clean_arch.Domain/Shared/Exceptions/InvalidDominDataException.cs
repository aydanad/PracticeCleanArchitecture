using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Shared.Exceptions
{
    public class InvalidDominDataException: Exception
    {
        public InvalidDominDataException()
        {

        }
        public InvalidDominDataException(string message) : base(message)
        {

        }
    }
}
