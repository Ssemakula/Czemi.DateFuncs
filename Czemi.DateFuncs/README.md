# Czemi Date Functions

A comprehensive .NET library for working with date ranges and date parsing, providing convenient methods to handle common date operations like getting week ranges, month ranges, quarters, and flexible string-to-date conversions.

## Features

- **Date Range Operations**: Get date ranges for weeks, months, quarters, and years
- **Flexible Date Parsing**: Parse date strings with custom formats or automatic detection
- **"To-Date" Ranges: Get ranges from the start of a period to a specific date
- **Previous Period Ranges**: Easily get ranges for previous weeks, months, quarters, and years
- **Auto-Swapping Date Range**: `DateRange` class automatically ensures Start is before End
- **Nullable Date Handling**: Allow null values for date ranges
- **Static Factory Methods**: Create common date ranges with `DateRange.ThisWeek()`, `DateRange.ThisMonth()`, etc.

## Installation

Install via NuGet Package Manager:
`Install-Package Czemi.DateFuncs`

Or via .NET CLI:
`dotnet add package Czemi.DateFuncs`


## Compatibility

- .NET Standard 2.0
- .NET 8.0

## Usage

`using Czemi.DateFuncs;`


## API Reference

### DateFunc Class

#### Days Methods
- `GetDaysRange(int days)` / `GetDaysRange(DateTime, int)` - Get range for a number of days

#### Week Methods
- `GetWeekRange()` / `GetWeekRange(DateTime)` / `GetWeeksRange(DateTime , int )` - Get week range (Monday-Sunday)
- `GetPrevWeekRange()` / `GetPrevWeekRange(DateTime)` / `GetPrevWeekRange(DateTime, int)` - Get previous week range
- `GetWeek2DateRange()` / `GetWeek2DateRange(DateTime)` / `GetWeek2DateRange(DateTime, int)` - Get week-to-date range

#### Month Methods
- `GetMonthEnd()` / `GetMonthEnd(DateTime)` / `GetMonthEnd(DateTime, int)` - Get last day of month
- `GetMonthRange()` / `GetMonthRange(DateTime)` / `GetMonthRange(DateTime, int)` - Get full month range
- `GetPrevMonthRange()` / `GetPrevMonthRange(DateTime)` / `GetPrevMonthRange(DateTime, int)` - Get previous month range
- `GetMonth2DateRange()` / `GetMonth2DateRange(DateTime)` / `GetMonth2DateRange(DateTime, int)` - Get month-to-date range
- 

#### Quarter Methods
- `GetQuarterRange()` / `GetQuarterRange(DateTime)` / `GetQuarterRange(DateTime, int)` - Get quarter range
- `GetPrevQuarterRange()` / `GetPrevQuarterRange(DateTime)` / `GetPrevQuarterRange(DateTime, int)` - Get previous quarter range
- `GetQuarter2DateRange()` / `GetQuarter2DateRange(DateTime)` / `GetQuarter2DateRange(DateTime, int)` - Get quarter-to-date range

#### Year Methods
- `GetYearRange()` / `GetYearRange(DateTime)` - Get full year range
- `GetPrevYearRange()` / `GetPrevYearRange(DateTime)` - Get previous year range
- `GetYear2DateRange()` / `GetYear2DateRange(DateTime)` - Get year-to-date range

#### String Extensions
- `ToDate(this string input, string format = "")` - Parse string to DateTime with optional format

### DateRange Class

#### Properties
- `Start` - Start date of the range
- `End` - End date of the range

#### Static Factory Methods
- `Days2Date(int)` - Range number of days to current date
- `Days2Date(DateTime, int)` - Range number of days to specified date
- `ThisWeek()` - Current week range
- `Week()` - Current week range
- `Week(DateTime)` - Week of specified date
- `LastWeek()` - Previous week range
- `PrevWeek()` - Previous week range
- `PrevWeek(DateTime)` - Previous week range
- `ThisWeek2Date()` - Current week range
- `PrevWeek2Date()` - Previous week range
- `PrevWeek2Date(DateTime)` - Previous week range of specified date
- `Week2Date()` - Current week range to date
- `Week2Date(DateTime)` - Week range of specified date to date
- `Week2Date(DateTime, int)` - Week range of specified date to date with specified number of weeks to date
- `Week2Date(int)` - Week range with specified number of weeks to date
- `ThisMonth()` - Current month range
- `Month()` - Current month range
- `LastMonth()` - Previous month range
- `PrevMonth()` - Previous month range
- `PrevMonth(DateTime)` - Previous month range of a specified date
- `MonthsRange()` - Current month range
- `MonthsRange(DateTime)` - Month range of specified date
- `MonthsRange(DateTime, int months)` - Month range of specified date with specified number of months
- `MonthsRange(int months)` - Month range with specified number of months
- `Months2Date()` - Current month range to date
- `PrevMonths2Date()` - Previous month range to date
- `PrevMonths2Date(DateTime)` - Previous month range of specified date to date
- `ThisQuarter()` - Current quarter range
- `Quarter()` - Current quarter range
- `Quarter(DateTime)` - Quarter range of specified date
- `Quarter(DateTime, int quarters)` - Quarter range of specified date with specified number of quarters
- `Quarter(int quarters)` - Quarter range with specified number of quarters
- `LastQuarter()` - Previous quarter range
- `PrevQuarter()` - Previous quarter range
- `PrevQuarter(DateTime)` - Previous quarter range of specified date
- `PrevQuarter(int quarters)` - Previous quarter range with specified number of quarters
- `PrevQuarter(DateTime, int quarters)` - Previous quarter range of specified date with specified number of quarters
- `Quarter2Date()` - Current quarter range to date
- `Quarter2Date(DateTime)` - Current quarter range of specified date to date
- `Quarter2Date(DateTime, int quarters)` - Current quarter range of specified date to date with specified number of quarters
- `Quarter2Date(int quarters)` - Current quarter range to date with specified number of quarters
- `LastQuarter2Date()` - Previous quarter range to date
- `PrevQuarter2Date(DateTime)` - Previous quarter range of specified date to date
- `ThisYear()` - Current year range
- `Year()` - Current year range
- `LastYear()` - Previous year range
- `PrevYear()` - Previous year range
- `LastYear2Date()` - Previous year range to date
- `PrevYear2Date()` - Previous year range to date
- `PrevYear2Date(DateTime)` - Previous year range of specified date to date
- `ThisYear2Date()` - Current year range to date
- `Year2Date(DateTime)` - Current year range of specified date to date

#### Methods
- `ToString()` - Returns formatted string representation

## Examples

##### Get sales data for current month 
`var currentMonth = DateRange.ThisMonth();` 
`var sales = GetSales(currentMonth.Start, currentMonth.End);`
##### Compare this quarter vs last quarter var 
`thisQuarter = DateRange.ThisQuarter();` 
`var lastQuarter = DateRange.LastQuarter();` 
`var comparison = CompareSales(thisQuarter, lastQuarter);`
##### Year-to-date analysis 
`var ytd = DateFunc.GetYear2DateRange(); `
`var ytdRevenue = CalculateRevenue(ytd.Start, ytd.End);`

#### Getting Month End Dates
##### Current month end 
`var thisMonthEnd = DateFunc.GetMonthEnd();` 
`Console.WriteLine($"This month ends on: {thisMonthEnd}");`
##### Specific month end 
`var febEnd = DateFunc.GetMonthEnd(new DateTime(2028, 2, 1));` 
`Console.WriteLine($"February 2028 ends on: {febEnd}");` // 2/29/2028 (leap year)
##### Get the last day of the current month 
`DateTime monthEnd = DateFunc.GetMonthEnd();`
##### Get the last day of a specific month 
`DateTime specificMonthEnd = DateFunc.GetMonthEnd(new DateTime(2023, 2, 10));` // Returns: 28/02/2023

##### Get a date range for a nuer of days
`DateRange last7Days = DateFunc.GetDaysRange(-7);` // Last 7 days from today
`DateRange next7Days = DateFunc.GetDaysRange(new DateTime(2025,11,1), 7);` // Next 7 days from date
##### Get range from start of month to today 
`DateRange monthToDate = DateFunc.GetMonth2DateRange();`
##### Get range from start of quarter to today 
`DateRange quarterToDate = DateFunc.GetQuarter2DateRange();`
##### Get range from start of year to today 
`DateRange yearToDate = DateFunc.GetYear2DateRange();`
##### Get range from start of week to today 
`DateRange weekToDate = DateFunc.GetWeek2DateRange();`

##### Get current week range (Monday to Sunday) 
`DateRange thisWeek = DateFunc.GetWeekRange();` 
// Or using static factory method `DateRange thisWeek = DateRange.ThisWeek();`

##### Get current month range 
`DateRange thisMonth = 
DateFunc.GetMonthRange();` // Or `DateRange thisMonth = DateRange.ThisMonth();`

##### Get current quarter range 
`DateRange thisQuarter = DateFunc.GetQuarterRange();` 
// Or `DateRange thisQuarter = DateRange.ThisQuarter();`

##### Get current year range 
`DateRange thisYear = DateFunc.GetYearRange();` 
// Or `DateRange thisYear = DateRange.ThisYear();`

##### Get previous periods 
`DateRange lastWeek = DateFunc.GetPrevWeekRange();`
`DateRange lastMonth = DateRange.LastMonth();` 
`DateRange lastQuarter = DateRange.LastQuarter();` 
`DateRange lastYear = DateRange.LastYear();`



### Date Ranges with Specific Dates

`var specificDate = new DateTime(2023, 5, 15);`
##### Get the week that contains this date 
`DateRange week = DateFunc.GetWeekRange(specificDate);`
##### Get the month that contains this date 
`DateRange month = DateFunc.GetMonthRange(specificDate);`
##### Get month-to-date for a specific date 
`DateRange mtd = DateFunc.GetMonth2DateRange(specificDate);`

### String to Date Parsing

##### Parse with custom format 
`var (date, success) = "2023-11-07".ToDate("yyyy-MM-dd");`
##### Automatic parsing (supports multiple formats) 
`var (date2, success2) = "07/11/2023".ToDate();` 
`var (date3, success3) = "20231107".ToDate();` 
##### yyyyMMdd format var (date4, success4) = "2023-11-07".ToDate(); 
`var (date5, success5) = "07-11-2023".ToDate();`
##### Handles various separators: /, -, ., :, space 
`var (date6, success6) = "2023.11.07".ToDate();`

#### Working with DateRange Objects

##### Create a date range 
`var range = new DateRange();` 
`range.Start = new DateTime(2023, 1, 1);` 
`range.End = new DateTime(2023, 12, 31);`
##### Auto-swapping: if you set Start > End, they automatically swap 

`range.Start = new DateTime(2024, 1, 1);` // Automatically swaps // Now: Start = 2023-12-31, End = 2024-01-01
##### Display range 
`Console.WriteLine(range.ToString());` // Output: *"1/01/2023 to 1/01/2024"*
##### Access start and end dates 
`DateTime start = range.Start;` `DateTime end = range.End;`

## License

Copyright (c) Ssemakula Mukiibi

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Author

**Ssemakula Mukiibi**  
Czemi

## Repository

[https://github.com/Ssemakula/Czemi.DateFuncs](https://github.com/Ssemakula/Czemi.DateFuncs)
