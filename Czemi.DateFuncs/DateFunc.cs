using System;
using System.Collections.Generic;
using System.Text;

namespace Czemi.DateFuncs
{
    public static partial class DateFunc
    {
        //-------------------------------Days-----------------------------------------------------------------//
        public static DateRange GetDaysRange(DateTime date, int days)
        {
            DateTime tempDate = date.AddDays(days);
            return new DateRange
            {
                Start = tempDate < date ? tempDate : date,
                End = tempDate < date ? date : tempDate
            };
        }

        public static DateRange GetDaysRange(int days)
        {
            return GetDaysRange(DateTime.Now, days);
        }

        //----------------------------------------Week-----------------------------------------------------------------//
        public static DateRange GetWeekRange(DateTime date)
        {
            // Calculate offset where Monday is the first day of the week
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;

            return new DateRange
            {
                Start = date.AddDays(-diff).Date,
                End = date.AddDays(6 - diff).Date
            };
        }

        public static DateRange GetWeekRange()
        {
            return GetWeekRange(DateTime.Now);
        }

        public static DateRange GetWeeksRange(DateTime date, int weeks)
        {
            DateTime tempDate = date.AddDays(weeks * 7);
            return new DateRange
            {
                Start = GetWeekStart(tempDate < date ? tempDate : date),
                End = GetWeekEnd(tempDate < date ? date : tempDate)
            };
        }

        public static DateRange GetWeeksRange(int weeks)
        {
            return GetWeeksRange(DateTime.Now, weeks);
        }

        public static DateRange GetPrevWeekRange(DateTime date)
        {
            return GetWeekRange(date.AddDays(-7));
        }

        public static DateRange GetPrevWeekRange()
        {
            return GetPrevWeekRange(DateTime.Now);
        }

        public static DateRange GetWeek2DateRange(DateTime date)
        {
            DateRange range = GetWeekRange(date);
            range.End = date;

            return range;
        }

        public static DateRange GetWeek2DateRange()
        {
            return GetWeek2DateRange(DateTime.Now);
        }

        public static DateRange GetWeek2DateRange(DateTime date, int weeks)
        {
            DateRange range = GetWeeksRange(date, weeks);
            if (weeks < 0)
            {
                range.End = date;
            }
            else
            {
                range.Start = date;
            }
            return range;
        }

        public static DateRange GetWeek2DateRange(int weeks)
        {
            return GetWeek2DateRange(DateTime.Now, weeks);
        }

        public static DateRange GetPrevWeek2DateRange(DateTime date)
        {
            DateRange range = GetPrevWeekRange(date);
            range.End = date;

            return range;
        }

        public static DateRange GetPrevWeek2DateRange()
        {
            return GetPrevWeek2DateRange(DateTime.Now);
        }

        public static DateTime GetWeekStart(DateTime date)
        {
            return GetWeekRange(date).Start;
        }

        public static DateTime GetWeekStart()
        {
            return GetWeekStart(DateTime.Now);
        }

        public static DateTime GetWeekEnd(DateTime date)
        {
            return GetWeekRange(date).End;
        }

        public static DateTime GetWeekEnd()
        {
            return GetWeekEnd(DateTime.Now);
        }

        //--------------------------Months----------------------------------------------------------------------//
        public static DateTime GetMonthEnd(DateTime date)
        {
            int monthEndDay = DateTime.DaysInMonth(date.Year, date.Month);

            return new DateTime(date.Year, date.Month, monthEndDay);
        }

        public static DateTime GetMonthEnd()
        {
            return GetMonthEnd(DateTime.Now);
        }

        public static DateTime GetMonthStart(DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        public static DateTime GetMonthStart()
        {
            return GetMonthStart(DateTime.Now);
        }

        public static DateRange GetMonthRange(DateTime date)
        {

            DateRange range = new DateRange
            {
                Start = new DateTime(date.Year, date.Month, 1),
                End = GetMonthEnd(date)
            };

            return range;
        }

        public static DateRange GetMonthRange()
        {
            return GetMonthRange(DateTime.Now);
        }

        public static DateRange GetMonthRange(DateTime date, int months)
        {
            DateTime tempDate = date.AddMonths(months);

            return new DateRange
            {
                Start = GetMonthStart(tempDate < date ? tempDate : date),
                End = GetMonthEnd(tempDate < date ? date : tempDate)
            };
        }

        public static DateRange GetMonthRange(int months)
        {
            return GetMonthRange(DateTime.Now, months);
        }

        public static DateRange GetPrevMonthRange(DateTime date)
        {
            DateTime tempDate = new DateTime(date.Year, date.Month - 1, date.Day);
            DateRange range = GetMonthRange(tempDate);
            return range;
        }

        public static DateRange GetPrevMonth2DateRange(DateTime date)
        {
            DateTime tempDate = new DateTime(date.Year, date.Month, 1).AddMonths(-1);
            return GetMonth2DateRange(tempDate);
        }

        public static DateRange GetPrevMonth2DateRange()
        {
            return GetPrevMonth2DateRange(DateTime.Now);
        }

        public static DateRange GetPrevMonthRange()
        {
            return GetPrevMonthRange(DateTime.Now);
        }

        public static DateRange GetMonth2DateRange(DateTime date)
        {
            DateRange range = GetMonthRange(date);
            range.End = date;

            return range;
        }

        public static DateRange GetMonth2DateRange(DateTime date, int months)
        {
            DateRange range = GetMonthRange(date, months);
            if (months < 0)
            {
                range.End = date;
            }
            else
            {
                range.Start = date;
            }

            return range;
        }

        public static DateRange GetMonth2DateRange(int months)
        {
            return GetMonth2DateRange(DateTime.Now, months);
        }

        public static DateRange GetMonth2DateRange()
        {
            return GetMonth2DateRange(DateTime.Now);
        }

        //-------------------------------------Quarters-------------------------------------------------------------//
        public static DateRange GetQuarterRange(DateTime thisDate)
        {
            var result = new DateRange();
            int inMonth, inYear;
            int quarter;

            inMonth = thisDate.Month;
            inYear = thisDate.Year;
            quarter = (inMonth - 1) / 3;
            switch (quarter)
            {
                case 0:
                    result.Start = new DateTime(inYear, 1, 1);
                    result.End = new DateTime(inYear, 3, 31);
                    break;

                case 1:
                    result.Start = new DateTime(inYear, 4, 1);
                    result.End = new DateTime(inYear, 6, 30);
                    break;

                case 2:
                    result.Start = new DateTime(inYear, 7, 1);
                    result.End = new DateTime(inYear, 9, 30);
                    break;

                case 3:
                    result.Start = new DateTime(inYear, 10, 1);
                    result.End = new DateTime(inYear, 12, 31);
                    break;

                default: //Not likely to happen unless .NET breaks
                    result.Start = new DateTime(inYear, 1, 1);
                    result.End = new DateTime(inYear, 3, 31);
                    break;
            }
            return result;
        }

        public static DateRange GetQuarterRange(DateTime date, int quarters)
        {
            DateTime quaterDate = date.AddMonths(3 * quarters);
            return GetQuarterRange(quaterDate);
        }

        public static DateRange GetQuarterRange()
        {
            return GetQuarterRange(DateTime.Now);
        }

        public static DateRange GetQuarterRange(int quarters)
        {
            return GetQuarterRange(DateTime.Now, quarters);
        }

        public static DateRange GetPrevQuarterRange(DateTime date, int quarters)
        {
            return GetQuarterRange(date, -quarters);
        }
        public static DateRange GetPrevQuarterRange(int quarters)
        {
            return GetPrevQuarterRange(DateTime.Now, quarters);
        }

        public static DateRange GetPrevQuarterRange(DateTime date)
        {
            return GetPrevQuarterRange(date, 1);
        }

        public static DateRange GetPrevQuarterRange()
        {
            return GetPrevQuarterRange(DateTime.Now);
        }

        public static DateRange GetPrevQuarter2DateRange(DateTime date)
        {
            DateTime quaterDate = date.AddMonths(-3);
            return GetQuarter2DateRange(quaterDate);
        }

        public static DateRange GetPrevQuarter2DateRange()
        {
            return GetPrevQuarter2DateRange(DateTime.Now);
        }

        public static DateRange GetQuarter2DateRange(DateTime date, int quarters)
        {
            DateRange range = GetQuarterRange(date, quarters);
            range.End = date;

            return range;
        }

        public static DateRange GetQuarter2DateRange(DateTime date)
        {
            DateRange range = GetQuarter2DateRange(date, 0);
            range.End = date;

            return range;
        }

        public static DateRange GetQuarter2DateRange(int quarters)
        {
            return GetQuarter2DateRange(DateTime.Now, quarters);
        }

        public static DateRange GetQuarter2DateRange()
        {
            return GetQuarter2DateRange(DateTime.Now);
        }

        public static DateTime GetQuarterStart(DateTime date, int quarters)
        {
            return GetQuarterRange(date, quarters).Start;
        }

        public static DateTime GetQuarterStart(DateTime date)
        {
            return GetQuarterStart(date, 0);
        }

        public static DateTime GetQuarterStart(int quarters)
        {
            return GetQuarterStart(DateTime.Now, quarters);
        }

        public static DateTime GetQuarterStart()
        {
            return GetQuarterStart(DateTime.Now, 0);
        }

        public static DateTime GetQuarterEnd(DateTime date, int quarters)
        {
            return GetQuarterRange(date, quarters).End;
        }

        public static DateTime GetQuarterEnd(DateTime date)
        {
            return GetQuarterEnd(date, 0);
        }

        public static DateTime GetQuarterEnd(int quarters)
        {
            return GetQuarterEnd(DateTime.Now, quarters);
        }

        public static DateTime GetQuarterEnd()
        {
            return GetQuarterEnd(DateTime.Now, 0);
        }

        //-------------------------------------------------------Year---------------------------------------------//
        public static DateRange GetYearRange(DateTime date)
        {
            DateRange range = new DateRange
            {
                Start = new DateTime(date.Year, 1, 1),
                End = new DateTime(date.Year, 12, 31)
            };

            return range;
        }

        public static DateRange GetYearRange()
        {
            return GetYearRange(DateTime.Now);
        }

        public static DateRange GetYear2DateRange(DateTime date)
        {
            DateRange range = GetYearRange(date);
            range.End = date;

            return range;
        }

        public static DateRange GetYear2DateRange()
        {
            return GetYear2DateRange(DateTime.Now);
        }

        public static DateRange GetPrevYearRange(DateTime date)
        {
            return GetYearRange(date.AddYears(-1));
        }

        public static DateRange GetPrevYearRange()
        {
            return GetPrevYearRange(DateTime.Now);
        }

        public static DateRange GetPrevYear2DateRange(DateTime date)
        {
            DateRange range = GetPrevYearRange(date);
            range.End = date;
            return range;
        }

        public static DateRange GetPrevYear2DateRange()
        {
            return GetPrevYear2DateRange(DateTime.Now);
        }

        public static DateTime GetYearStart(DateTime date)
        {
            return new DateTime(date.Year, 1, 1);
        }

        public static DateTime GetYearStart()
        {
            return GetYearStart(DateTime.Now);
        }

        public static DateTime GetYearEnd(DateTime date)
        {
            return new DateTime(date.Year, 12, 31);
        }

        public static DateTime GetYearEnd()
        {
            return GetYearEnd(DateTime.Now);
        }
    }
}