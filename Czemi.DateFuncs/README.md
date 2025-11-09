# DateFuncs #

## DateRange ##
```
Class DateRange {
  DateTime Start;
  DateTime End;
}
```
## DateFunc ##
```
Where the date is not given DateTime.Now is used.
```
	DateTime GetMonthEnd(DateTime date) 
    DateTime GetMonthStart(DateTime date)
	DateRange GetMonthRange(DateTime date)
    DateRange GetPrevMonthRange(DateTime date)
    DateRange GetMonth2DateRange(DateTime date)
    DateTime GetQuarterStart(DateTime date)
    DateTime GetQuarterEnd(DateTime date)
	DateRange GetQuarterRange(DateTime thisDate)
    DateRange GetPrevQuarterRange(DateTime date)
    DateRange GetQuarter2DateRange(DateTime date)
    DateTime GetWeekStart(DateTime date)
    DateTime GetWeekEnd(DateTime date)
	DateRange GetWeekRange(DateTime date)
    DateRange GetPrevWeekRange(DateTime date)
    DateRange GetWeek2DateRange(DateTime date)
    DateTime GetYearStart(DateTime date)
    DateTime GetYearEnd(DateTime date)
	DateRange GetYearRange(DateTime date)
    DateRange GetPrevYearRange(DateTime date)
    DateRange GetYear2DateRange(DateTime date)
    
 ## String to Date ##   
    (DateTime Date, bool Success) ToDate(this string input, string format = "")

 # Other Things #
 Written using C# v 12 +
 Targeted to .NET 2.0 and .NET 8.0, to ensure broad compatibility
 Code should be framework and platform independent

 Licensed under [MIT Licence](https://opensource.org/license/mit)
 
  
