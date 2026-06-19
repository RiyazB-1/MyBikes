using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibMyBikes.bus
{
    public class Validator
    {
        public static bool IsValidRangeMonth(int value)
        {
            if (value >= 1 && value <= 12)
            {
                return true;

            }
            else return false;
        }

        public static bool IsValidRangeDay(int value)
        {
            if (value >= 1 && value <= 31)
            {
                return true;

            }
            else return false;
        }

        public static bool IsValidRangeYear(int value)
        {
            if (value >= 1950 && value <= 2021)
            {
                return true;

            }
            else return false;
        }

        public static bool IsNullOrEmpty(string value)
        {
            bool flag = false;
            if (string.IsNullOrEmpty(value))
            {
                flag = true;
            }
            return flag;
        }

        public static bool IsNumber(string value)
        {
            int cpt = 0;

            for (int index = 0; index < value.Length; index++)
            {
                if (!Char.IsNumber(value[index]))
                {
                    cpt++; //characters that are NOT a DIGIT
                }
            }
            if (cpt > 0) return false;
            else return true;
        }

        public static bool IsDigit(string value)
        {
            int cpt = 0;

            for (int index = 0; index < value.Length; index++)
            {
                if (!Char.IsDigit(value[index]))
                {
                    cpt++; //characters that are NOT a DIGIT
                }
            }
            if (cpt > 0) return false;
            else return true;
        }


        //static long num1 = 0;
        //public static bool dataLong(string serialNumber)
        //{
        //    bool convertible = long.TryParse(serialNumber, out num1);
        //    if (convertible == true)
        //        return convertible;
        //    else
        //        return convertible;
        //}

        //static double num2 = 0;
        //public static bool dataDouble(string speed)
        //{
        //    bool convertible = double.TryParse(speed, out num2);
        //    if (convertible == true)
        //        return convertible;
        //    else
        //        return convertible;
        //}

        //public static bool noData(string value)
        //{
        //    if (value == "")
        //        return false;
        //    else
        //        return true;
        //}
    }
}
