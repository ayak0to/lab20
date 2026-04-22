using System;
using System.Collections.Generic;
using System.Text;

namespace Lab20
{
    public static class DateCalculator
    {
        public static int GetDaysDifference(MyDate d1, MyDate d2)
        {
            try {
                DateTime date1 = d1.ToDateTime();
                DateTime date2 = d2.ToDateTime();

                return Math.Abs((date2 - date1).Days);
            }
            catch (Exception ex) { 
                throw new Exception("An error occurred while calculating the difference in days between the two dates.", ex);
            }
        }
    }
}
