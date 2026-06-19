using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibMyBikes.bus
{
    public class NotInRangeException : Exception
    {
        //private data: general message
        private static string message = "value is out of  the range \n\t\t--Message from NotInRangeExceptio Exception class";

        //public constructors
        public NotInRangeException() : base(message)
        {
            
        }

        public NotInRangeException(string msg) : base(msg)
        {

        }
    }
}
