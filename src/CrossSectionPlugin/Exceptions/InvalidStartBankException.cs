using System;
#if NETFRAMEWORK
using System.Runtime.Serialization;
#endif

namespace CrossSectionPlugin.Exceptions
{
    [Serializable]
    public class InvalidStartBankException : Exception
    {
        public InvalidStartBankException()
        {
        }

        public InvalidStartBankException(string message) : base(message)
        {
        }

        public InvalidStartBankException(string message, Exception innerException) : base(message, innerException)
        {
        }

#if NETFRAMEWORK
        // This method is only relevant for net472's AppDomain-based plugin loading, which is not used in net10.0.
        // net10.0 will warn that the constructor is obsolete (SYSLIB0051)
        protected InvalidStartBankException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
#endif
    }
}