using Czemi.DateFuncs;

namespace DateFuncs.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void GetMonthEnd_ReturnsLastDayOfMonth()
        {
            var date = new DateTime(2023, 2, 15);
            var result = DateFunc.GetMonthEnd(date);
            Assert.Equal(new DateTime(2023, 2, 28), result);
        }

        [Fact]
        public void GetMonthEnd_NoArg_ReturnsCurrentMonthEnd()
        {
            var now = DateTime.Now;
            var expected = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
            var result = DateFunc.GetMonthEnd();
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GetMonthRange_ReturnsCorrectRange()
        {
            var date = new DateTime(2023, 2, 15);
            var range = DateFunc.GetMonthRange(date);
            Assert.Equal(new DateTime(2023, 2, 1), range.Start);
            Assert.Equal(new DateTime(2023, 2, 28), range.End);
        }

        [Fact]
        public void GetPrevMonthRange_ReturnsPreviousMonthRange()
        {
            var date = new DateTime(2023, 3, 15);
            var range = DateFunc.GetPrevMonthRange(date);
            Assert.Equal(new DateTime(2023, 2, 1), range.Start);
            Assert.Equal(new DateTime(2023, 2, 28), range.End);
        }

        [Fact]
        public void GetMonth2DateRange_ReturnsRangeToDate()
        {
            var date = new DateTime(2023, 2, 15);
            var range = DateFunc.GetMonth2DateRange(date);
            Assert.Equal(new DateTime(2023, 2, 1), range.Start);
            Assert.Equal(date, range.End);
        }

        [Fact]
        public void GetQuarterRange_ReturnsCorrectQuarter()
        {
            var date = new DateTime(2023, 5, 10);
            var range = DateFunc.GetQuarterRange(date);
            Assert.Equal(new DateTime(2023, 4, 1), range.Start);
            Assert.Equal(new DateTime(2023, 6, 30), range.End);
        }

        [Fact]
        public void GetPrevQuarterRange_ReturnsPreviousQuarter()
        {
            var date = new DateTime(2023, 5, 10);
            var range = DateFunc.GetPrevQuarterRange(date);
            Assert.Equal(new DateTime(2023, 1, 1), range.Start);
            Assert.Equal(new DateTime(2023, 3, 31), range.End);
        }

        [Fact]
        public void GetQuarter2DateRange_ReturnsQuarterToDate()
        {
            var date = new DateTime(2023, 5, 10);
            var range = DateFunc.GetQuarter2DateRange(date);
            Assert.Equal(new DateTime(2023, 4, 1), range.Start);
            Assert.Equal(date, range.End);
        }

        [Fact]
        public void GetWeekRange_ReturnsCorrectWeek()
        {
            var date = new DateTime(2023, 11, 8); // Wednesday
            var range = DateFunc.GetWeekRange(date);
            Assert.Equal(new DateTime(2023, 11, 6), range.Start); // Monday
            Assert.Equal(new DateTime(2023, 11, 12), range.End); // Sunday
        }

        [Fact]
        public void GetPrevWeekRange_ReturnsPreviousWeek()
        {
            var date = new DateTime(2023, 11, 8); // Wednesday
            var range = DateFunc.GetPrevWeekRange(date);
            Assert.Equal(new DateTime(2023, 10, 30), range.Start);
            Assert.Equal(new DateTime(2023, 11, 5), range.End);
        }

        [Fact]
        public void GetWeek2DateRange_ReturnsWeekToDate()
        {
            var date = new DateTime(2023, 11, 8);
            var range = DateFunc.GetWeek2DateRange(date);
            Assert.Equal(new DateTime(2023, 11, 6), range.Start);
            Assert.Equal(date, range.End);
        }

        [Fact]
        public void GetYearRange_ReturnsFullYear()
        {
            var date = new DateTime(2023, 5, 10);
            var range = DateFunc.GetYearRange(date);
            Assert.Equal(new DateTime(2023, 1, 1), range.Start);
            Assert.Equal(new DateTime(2023, 12, 31), range.End);
        }

        [Fact]
        public void GetPrevYearRange_ReturnsPreviousYear()
        {
            var date = new DateTime(2023, 5, 10);
            var range = DateFunc.GetPrevYearRange(date);
            Assert.Equal(new DateTime(2022, 1, 1), range.Start);
            Assert.Equal(new DateTime(2022, 12, 31), range.End);
        }

        [Fact]
        public void GetYear2DateRange_ReturnsYearToDate()
        {
            var date = new DateTime(2023, 5, 10);
            var range = DateFunc.GetYear2DateRange(date);
            Assert.Equal(new DateTime(2023, 1, 1), range.Start);
            Assert.Equal(date, range.End);
        }

        [Fact]
        public void ToDate_CustomFormat_Valid()
        {
            var input = "2023-11-07";
            var (date, success) = input.ToDate("yyyy-MM-dd");
            Assert.True(success);
            Assert.Equal(new DateTime(2023, 11, 7), date);
        }

        [Fact]
        public void ToDate_CustomFormat_InvalidFormat()
        {
            var input = "2023-11-07";
            var (date, success) = input.ToDate("invalid-format");
            Assert.False(success);
            Assert.Equal(default, date);
        }

        [Fact]
        public void ToDate_NoSeparators_Valid()
        {
            var input = "20231107";
            var (date, success) = input.ToDate();
            Assert.True(success);
            Assert.Equal(new DateTime(2023, 11, 7), date);
        }

        [Fact]
        public void ToDate_FlexibleParsing_Valid()
        {
            var input = "07/11/2023";
            var (date, success) = input.ToDate();
            Assert.True(success);
            Assert.Equal(new DateTime(2023, 11, 7), date);
        }

        [Fact]
        public void ToDate_EmptyOrWhitespace_ReturnsFalse()
        {
            var input = "   ";
            var (date, success) = input.ToDate();
            Assert.False(success);
            Assert.Equal(default, date);
        }

        [Fact]
        public void ToDate_InvalidDate_ReturnsFalse()
        {
            var input = "not-a-date";
            var (date, success) = input.ToDate();
            Assert.False(success);
            Assert.Equal(default, date);
        }
    }
}