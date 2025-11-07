using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Czemi.DateFuncs
{
    public static partial class DateFunc
    {
        public static (DateTime Date, bool Success) ToDate(this string input, string format = "")
        {
            if (string.IsNullOrWhiteSpace(input))
                return (default, false);

            input = input.Trim();

            // --- 1️⃣ Custom format path ---
            if (!string.IsNullOrWhiteSpace(format))
            {
                try
                {
                    // Validate format string: TryParseExact will throw if invalid pattern.
                    if (DateTime.TryParseExact(input, format, CultureInfo.CurrentCulture,
                        DateTimeStyles.None, out var customDate))
                    {
                        return (customDate, true);
                    }
                    else
                    {
                        // The format is syntactically valid, but parsing failed.
                        return (default, false);
                    }
                }
                catch (FormatException)
                {
                    // Invalid custom format string
                    return (default, false);
                }
            }

            // --- 2️⃣ Flexible parsing path ---

            // Case: No separators (must be yyyyMMdd)
            if (Regex.IsMatch(input, @"^\d{8}$"))
            {
                if (DateTime.TryParseExact(input, "yyyyMMdd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                    return (d, true);
                else
                    return (default, false);
            }

            // Normalize separators: replace any of /, :, ., space with '-'
            string normalized = Regex.Replace(input, @"[\/:\.\s]", "-");

            // Common fallback formats
            string[] formats =
            {
            "yyyy-MM-dd", "yy-MM-dd",
            "dd-MM-yyyy", "dd-MM-yy",
            "MM-dd-yyyy", "MM-dd-yy"
        };

            // Try invariant formats first
            if (DateTime.TryParseExact(normalized, formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
                return (result, true);

            // Try system culture next (to catch e.g. dd/MM/yyyy locale formats)
            if (DateTime.TryParse(normalized, CultureInfo.CurrentCulture,
                DateTimeStyles.None, out result))
                return (result, true);

            return (default, false);
        }
    }
}