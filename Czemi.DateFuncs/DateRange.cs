using System;
using System.Collections.Generic;
using System.Text;

namespace Czemi.DateFuncs
{
    public class DateRange
    {
        private DateTime _start, _end;

        public DateRange()
        {
            _start = DateTime.MinValue;
            _end = DateTime.MaxValue;
        }

        public DateRange(DateTime start, DateTime end)
        {
            if (start > end)
            {
                _start = end;
                _end = start;
            }
            else
            {
                _start = start;
                _end = end;
            }
        }

        public DateTime Start
        {
            get { return _start; }
            set
            {
                if (value > _end)
                {
                    _start = _end;
                    _end = value;
                }
                else
                {
                    _start = value;
                }
            }
        }

        public DateTime End
        {
            get { return _end; }
            set
            {
                if (value < _start)
                {
                    _end = _start;
                    _start = value;
                }
                else
                {
                    _end = value;
                }
            }
        }

        // Factory method for creating a DateRange from two dates
        public static DateRange Days2Date(int days) => DateFunc.GetDays2DateRange(days);
        public static DateRange Day2Date(DateTime day, int days) => DateFunc.GetDays2DateRange(day, days);
        public static DateRange ThisWeek() => DateFunc.GetWeekRange();
        public static DateRange Week(DateTime day) => DateFunc.GetWeekRange(day);
        public static DateRange LastWeek() => DateFunc.GetPrevWeekRange();
        public static DateRange PrevWeek(DateTime day) => DateFunc.GetPrevWeekRange(day);
        public static DateRange ThisWeek2Date() => DateFunc.GetWeek2DateRange();
        public static DateRange PrevWeek2Date() => DateFunc.GetPrevWeek2DateRange();
        public static DateRange PrevWeek2Date(DateTime day) => DateFunc.GetPrevWeek2DateRange(day);
        public static DateRange Week2Date() => DateFunc.GetWeek2DateRange();
        public static DateRange Week2Date(DateTime day) => DateFunc.GetWeek2DateRange(day);
        public static DateRange Week2Date(DateTime day, int weeks) => DateFunc.GetWeek2DateRange(day, weeks);
        public static DateRange Week2Date(int week) => DateFunc.GetWeek2DateRange(week);
        public static DateRange ThisMonth() => DateFunc.GetMonthRange();
        public static DateRange Month(DateTime day) => DateFunc.GetMonthRange(day);
        public static DateRange LastMonth() => DateFunc.GetPrevMonthRange();
        public static DateRange PrevMonth(DateTime day) => DateFunc.GetPrevMonthRange(day);
        public static DateRange ThisMonth2Date() => DateFunc.GetMonth2DateRange();
        public static DateRange MonthRange() => DateFunc.GetMonthRange();
        public static DateRange MonthRange(DateTime day) => DateFunc.GetMonthRange(day);
        public static DateRange MonthRange(DateTime day, int months) => DateFunc.GetMonthRange(day, months);
        public static DateRange MonthRange(int months) => DateFunc.GetMonthRange(months);
        public static DateRange Month2Date(DateTime day) => DateFunc.GetMonth2DateRange(day);
        public static DateRange Month2Date(DateTime day, int months) => DateFunc.GetMonth2DateRange(day, months);
        public static DateRange Month2Date(int months) => DateFunc.GetMonth2DateRange(months);
        public static DateRange PrevMonth2Date() => DateFunc.GetPrevMonth2DateRange();
        public static DateRange PrevMonth2Date(DateTime day) => DateFunc.GetPrevMonth2DateRange(day);
        public static DateRange ThisQuarter() => DateFunc.GetQuarterRange();
        public static DateRange Quarter(DateTime day) => DateFunc.GetQuarterRange(day);
        public static DateRange LastQuarter() => DateFunc.GetPrevQuarterRange();
        public static DateRange PrevQuarter(DateTime day) => DateFunc.GetPrevQuarterRange(day);
        public static DateRange ThisQuarter2Date() => DateFunc.GetQuarter2DateRange();
        public static DateRange Quarter2Date(DateTime day) => DateFunc.GetQuarter2DateRange(day);
        public static DateRange LastQuarter2Date() => DateFunc.GetPrevQuarter2DateRange();
        public static DateRange PrevQuarter2Date(DateTime day) => DateFunc.GetPrevQuarter2DateRange(day);
        public static DateRange ThisYear() => DateFunc.GetYearRange();
        public static DateRange Year(DateTime day) => DateFunc.GetYearRange(day);
        public static DateRange LastYear() => DateFunc.GetPrevYearRange();
        public static DateRange PrevYear(DateTime day) => DateFunc.GetPrevYearRange(day);
        public static DateRange LastYear2Date() => DateFunc.GetPrevYear2DateRange();
        public static DateRange PrevYear2Date(DateTime day) => DateFunc.GetPrevYear2DateRange(day);
        public static DateRange ThisYear2Date() => DateFunc.GetYear2DateRange();
        public static DateRange Year2Date(DateTime day) => DateFunc.GetYear2DateRange(day);

        public override string ToString()
        {
            return $"{Start.ToShortDateString()} to {End.ToShortDateString()}";
        }
    }
}