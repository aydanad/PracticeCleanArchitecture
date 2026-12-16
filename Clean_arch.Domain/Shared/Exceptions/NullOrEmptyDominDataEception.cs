using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.Shared.Exceptions
{
    public class NullOrEmptyDominDataEception:BaseDomainException
    {
        public NullOrEmptyDominDataEception()
        {
            
        }
        public NullOrEmptyDominDataEception(string message):base(message)
        {
            
        }

        public static void CheckString(string value, string nameOfField)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new NullOrEmptyDominDataEception($"{nameOfField} is null or empty");
        }
    }
}
