using System;
using System.Collections.Generic;
using System.Text;

namespace Lab20
{
    public struct MyDate
    {
        public int Year;
        public int Month;
        public int Day;

        public MyDate(int year, int month, int day)
        {
            Year = year;
            Month = month;
            Day = day;
        }

        public DateTime ToDateTime()
        {
            return new DateTime(Year, Month, Day);
        }

        public override string ToString()
        {
            return $"{Year}/{Month}/{Day}";

        }
    }
}
