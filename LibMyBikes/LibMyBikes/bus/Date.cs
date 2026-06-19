using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibMyBikes.bus
{
    [Serializable]
    public class Date
    {
        private int day;
        private int month;
        private int year;

        public Date()
        {
            this.month = 01;
            this.day = 01;
            this.year = 1990;
        }
        //constructor with parameters
        public Date(int month, int day, int year)//month, day and year are the FORMAL parameters
        {
            this.month = month;
            this.day = day;
            this.year = year;
        }

        public int Day
        {
            get { return this.day; }
            set
            {
                if (!Validator.IsNullOrEmpty(Convert.ToString(value)) && Validator.IsValidRangeDay(value))
                {
                    this.day = value;
                }
                else
                {
                    NotNullException nnex = new NotNullException(" Validation and Message From the Setter: \n\t 1 <= MakeDay <= 31");
                    throw (nnex);
                }
            }
        }
        public int Month
        {
            get { return this.month; }
            set
            {
                if (!Validator.IsNullOrEmpty(Convert.ToString(value)) && Validator.IsValidRangeMonth(value))
                {
                    this.month = value;
                }
                else
                {
                    NotNullException nnex = new NotNullException(" Validation and Message From the Setter: \n\t 1 <= MakeMonth <= 12");
                    throw (nnex);
                }
            }
        }
        public int Year
        {
            get { return this.year; }
            set
            {
                if (!Validator.IsNullOrEmpty(Convert.ToString(value)) && Validator.IsValidRangeYear(value))
                {
                    this.year = value;
                }
                else
                {
                    NotNullException nnex = new NotNullException(" Validation and Message From the Setter: \n\t 1950 <= MakeYear <= 2021");
                    throw (nnex);
                }
            }
        }
        public override string ToString()
        {
            string temp;
            temp = this.month + "/" + this.day + "/" + this.year;
            return temp;
        }
        //public string GetStringDate()
        //{
        //    string temp;
        //    temp = this.month + "/" + this.day + "/" + this.year;
        //    return temp;
        //}
    }
}
