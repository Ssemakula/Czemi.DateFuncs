using System;
using Czemi.DateFuncs;
using Xunit;

public class DateFuncStringsTests
{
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