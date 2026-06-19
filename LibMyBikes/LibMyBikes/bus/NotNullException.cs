using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibMyBikes.bus
{
    public class NotNullException : Exception
    {
        private static string message = "General message -  Not null exception";

        public NotNullException() : base(message)
        { }

        public NotNullException(string msg) : base(msg)
        { }
    }
}
