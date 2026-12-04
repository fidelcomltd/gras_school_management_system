using System.Globalization;
using System.Text.RegularExpressions;
using SchoolManagement.Application.Abstractions.Pupils;
using SchoolManagement.Domain.Admissions;
using SchoolManagement.Domain.Pupils;

namespace SchoolManagement.Application.Pupils.Import;

/// <summary>
/// Cell-level parsing for bulk import (spec 6.5.13): forgiving about formatting, unforgiving about ambiguity. Each parser
/// returns <see langword="null"/> for a blank cell, and an error message instead of a guess when the text cannot be read.
/// </summary>
internal static partial class PupilImportCells
{
    /// <summary>Excel serials below this date from before 1 March 1900, where Excel's leap-year bug makes them ambiguous.</summary>
    private const double MinSerial = 61;

    /// <summary>31 December 9999.</summary>
    private const double MaxSerial = 2958465;

    private const string DateFormatMessage =
        "Enter the date as day/month/year or month/day/year with the year in full, for example 23/05/2018, or as 2018-05-23.";

    /// <summary>
    /// Which way <paramref name="column"/> writes its numeric dates, judged by the dates only one order can read: 23/05/2018
    /// is day first, 05/23/2018 month first (Google Forms writes MM-DD-YYYY and the school cannot change it). A column with
    /// no such date borrows <paramref name="otherColumn"/>'s, since a Google Forms sheet writes every date one way.
    /// </summary>
    /// <remarks>
    /// Day first, the template's order, when nothing shows month first, so a template file is read as it always was. Month
    /// first only on clear evidence: at least <see cref="MinMonthFirstEvidence"/> dates, outnumbering day-first ones
    /// <see cref="DecisiveRatio"/> to one. Day first likewise outnumbers month first. Anything closer, including one stray
    /// 04/13/2018 in a day-first file, is <see cref="ImportDateOrder.Unsettled"/>: dates that read both ways are refused,
    /// never guessed. Typed dates, serials, YYYY-MM-DD and short years carry no evidence.
    /// </remarks>
    public static ImportDateOrder DetectDateOrder(IEnumerable<ImportCell> column, IEnumerable<ImportCell> otherColumn)
    {
        var (dayFirst, monthFirst) = Evidence(column);
        if (dayFirst + monthFirst == 0)
        {
            (dayFirst, monthFirst) = Evidence(otherColumn);
        }

        return monthFirst == 0 ? ImportDateOrder.DayFirst
            : monthFirst >= MinMonthFirstEvidence && monthFirst >= DecisiveRatio * dayFirst ? ImportDateOrder.MonthFirst
            : dayFirst >= DecisiveRatio * monthFirst ? ImportDateOrder.DayFirst
            : ImportDateOrder.Unsettled;
    }

    private const int MinMonthFirstEvidence = 2;
    private const int DecisiveRatio = 3;

    private static (int DayFirst, int MonthFirst) Evidence(IEnumerable<ImportCell> cells)
    {
        var dayFirst = 0;
        var monthFirst = 0;
        foreach (var cell in cells)
        {
            if (cell.Date is not null || cell.Number is not null
                || Numeric().Match(cell.Text) is not { Success: true } match || match.Groups["y"].Value.Length != 4)
            {
                continue;
            }

            var first = int.Parse(match.Groups["a"].Value, CultureInfo.InvariantCulture);
            var second = int.Parse(match.Groups["b"].Value, CultureInfo.InvariantCulture);
            dayFirst += first > 12 && second is >= 1 and <= 12 ? 1 : 0;
            monthFirst += second > 12 && first is >= 1 and <= 12 ? 1 : 0;
        }

        return (dayFirst, monthFirst);
    }

    /// <summary>
    /// DD/MM/YYYY or MM/DD/YYYY (also with - or .) read in the column's <paramref name="order"/>, YYYY-MM-DD (also with
    /// /), or an Excel date serial. Two-digit years are refused, and so is a date only the other order can read, as a
    /// likely slip. Under <see cref="ImportDateOrder.Unsettled"/> a date that reads both ways is refused and one that reads
    /// only one way is read that way.
    /// </summary>
    public static bool TryDate(ImportCell cell, ImportDateOrder order, out DateOnly? date, out string? error)
    {
        date = null;
        error = null;
        if (cell.Date is { } typed)
        {
            date = DateOnly.FromDateTime(typed);
            return true;
        }

        if (cell.Number is { } serial)
        {
            return TrySerial(serial, out date, out error);
        }

        var text = cell.Text;
        if (text.Length == 0)
        {
            return true;
        }

        if (Numeric().Match(text) is { Success: true } numeric)
        {
            return TryNumeric(numeric, order, text, out date, out error);
        }

        if (YearFirst().Match(text) is { Success: true } yearFirst)
        {
            return TryCompose(yearFirst.Groups["y"].Value, yearFirst.Groups["m"].Value, yearFirst.Groups["d"].Value, text, out date, out error);
        }

        if (text.All(char.IsAsciiDigit) && double.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var textSerial))
        {
            return TrySerial(textSerial, out date, out error);
        }

        error = DateFormatMessage;
        return false;
    }

    /// <summary>Male or Female; M and F accepted.</summary>
    public static bool TrySex(ImportCell cell, out PupilSex? sex, out string? error)
    {
        sex = Lower(cell) switch
        {
            "" => null,
            "male" or "m" => PupilSex.Male,
            "female" or "f" => PupilSex.Female,
            _ => (PupilSex?)(PupilSex)(-1),
        };
        return Check(ref sex, out error, "Enter Male or Female.");
    }

    /// <summary>Yes or No; Y, N, True and False accepted.</summary>
    public static bool TryYesNo(ImportCell cell, out bool? answer, out string? error)
    {
        switch (Lower(cell))
        {
            case "":
                answer = null;
                error = null;
                return true;
            case "yes" or "y" or "true":
                answer = true;
                error = null;
                return true;
            case "no" or "n" or "false":
                answer = false;
                error = null;
                return true;
            default:
                answer = null;
                error = "Enter Yes or No, or leave it blank if the parent has not answered.";
                return false;
        }
    }

    /// <summary>New or Returning; blank is New.</summary>
    public static bool TryAdmissionType(ImportCell cell, out AdmissionType type, out string? error)
    {
        error = null;
        switch (Lower(cell))
        {
            case "" or "new":
                type = AdmissionType.New;
                return true;
            case "returning":
                type = AdmissionType.Returning;
                return true;
            default:
                type = AdmissionType.New;
                error = "Enter New or Returning.";
                return false;
        }
    }

    /// <summary>Father, Mother or Guardian.</summary>
    public static bool TryPrimaryContact(ImportCell cell, out ContactRole? role, out string? error)
    {
        role = Lower(cell) switch
        {
            "" => null,
            "father" => ContactRole.Father,
            "mother" => ContactRole.Mother,
            "guardian" => ContactRole.Guardian,
            _ => (ContactRole?)(ContactRole)(-1),
        };
        return Check(ref role, out error, "Enter Father, Mother or Guardian: the person the school telephones first.");
    }

    /// <summary>
    /// A+ to O- as a parent or a lab report writes it: case, spaces and punctuation ignored, and "O positive", "O+ve", "O pos",
    /// "O Rh+", "Blood group: O+" and a zero typed for the letter O all read. Optional (project lead, 2026-12-04): anything else, "don't know" included, is left
    /// blank rather than holding the row back.
    /// </summary>
    public static BloodGroup? BloodGroupOrBlank(ImportCell cell)
    {
        var text = Squash(cell)
            .Replace("bloodgroup", string.Empty, StringComparison.Ordinal)
            .Replace("group", string.Empty, StringComparison.Ordinal)
            .Replace("rhesus", string.Empty, StringComparison.Ordinal)
            .Replace("rhd", string.Empty, StringComparison.Ordinal)
            .Replace("rh", string.Empty, StringComparison.Ordinal)
            .Replace("positive", "+", StringComparison.Ordinal)
            .Replace("negative", "-", StringComparison.Ordinal)
            .Replace("pos", "+", StringComparison.Ordinal)
            .Replace("neg", "-", StringComparison.Ordinal)
            .Replace("+ve", "+", StringComparison.Ordinal)
            .Replace("-ve", "-", StringComparison.Ordinal);
        if (text.StartsWith('0'))
        {
            text = "o" + text[1..];
        }

        return text switch
        {
            "a+" => BloodGroup.APositive,
            "a-" => BloodGroup.ANegative,
            "b+" => BloodGroup.BPositive,
            "b-" => BloodGroup.BNegative,
            "ab+" => BloodGroup.AbPositive,
            "ab-" => BloodGroup.AbNegative,
            "o+" => BloodGroup.OPositive,
            "o-" => BloodGroup.ONegative,
            _ => null,
        };
    }

    /// <summary>
    /// AA, AS, SS, AC or SC, in either letter order, with or without a lab report's "Hb", and with spaces, dots, a slash or a
    /// dash between. Optional, like
    /// <see cref="BloodGroupOrBlank"/>: anything else is left blank.
    /// </summary>
    public static Genotype? GenotypeOrBlank(ImportCell cell) =>
        Squash(cell).Replace("-", string.Empty, StringComparison.Ordinal).Replace("hb", string.Empty, StringComparison.Ordinal) switch
        {
            "aa" => Genotype.AA,
            "as" or "sa" => Genotype.AS,
            "ss" => Genotype.SS,
            "ac" or "ca" => Genotype.AC,
            "sc" or "cs" => Genotype.SC,
            _ => null,
        };

    /// <summary>
    /// Phone text tidied for <c>ContactPhoneNumber</c>, which then judges it: spaces, dashes, dots and brackets dropped,
    /// <c>234...</c> given its plus, and the leading 0 restored that a spreadsheet strips when a phone is typed as a number.
    /// </summary>
    public static string? Phone(ImportCell cell)
    {
        var tidy = string.Concat(
            cell.Text.Where(character => !char.IsWhiteSpace(character) && character is not ('-' or '.' or '(' or ')')));
        if (tidy.Length == 0)
        {
            return null;
        }

        var digitsOnly = tidy.All(char.IsAsciiDigit);
        if (cell.Number is not null && digitsOnly && tidy.Length == 10)
        {
            return "0" + tidy;
        }

        return digitsOnly && tidy.Length == 13 && tidy.StartsWith("234", StringComparison.Ordinal) ? "+" + tidy : tidy;
    }

    /// <summary>The display form of every accepted blood group, for the template.</summary>
    public static readonly IReadOnlyList<string> BloodGroups = ["A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"];

    private static string Lower(ImportCell cell) => cell.Text.ToLower(CultureInfo.InvariantCulture);

    // Lower case, every kind of dash read as a minus, and spaces and the punctuation forms add around a value dropped.
    private static string Squash(ImportCell cell) => string.Concat(Lower(cell)
        .Select(character => character is '−' or '–' or '—' ? '-' : character)
        .Where(character => !char.IsWhiteSpace(character) && character is not ('.' or ':' or '/' or '(' or ')')));

    // An out-of-range enum value is this file's "unreadable" sentinel: it never escapes, Check turns it into the message.
    private static bool Check<T>(ref T? value, out string? error, string message)
        where T : struct, Enum
    {
        if (value is { } parsed && !Enum.IsDefined(parsed))
        {
            value = null;
            error = message;
            return false;
        }

        error = null;
        return true;
    }

    private static bool TrySerial(double serial, out DateOnly? date, out string? error)
    {
        if (serial is < MinSerial or > MaxSerial)
        {
            date = null;
            error = DateFormatMessage;
            return false;
        }

        date = DateOnly.FromDateTime(DateTime.FromOADate(Math.Floor(serial)));
        error = null;
        return true;
    }

    private static bool TryNumeric(Match numeric, ImportDateOrder order, string text, out DateOnly? date, out string? error)
    {
        var a = numeric.Groups["a"].Value;
        var b = numeric.Groups["b"].Value;
        var y = numeric.Groups["y"].Value;
        if (y.Length != 4)
        {
            return TryCompose(y, b, a, text, out date, out error);
        }

        var first = int.Parse(a, CultureInfo.InvariantCulture);
        var second = int.Parse(b, CultureInfo.InvariantCulture);
        var onlyDayFirst = first > 12 && second is >= 1 and <= 12;
        var onlyMonthFirst = second > 12 && first is >= 1 and <= 12;

        switch (order)
        {
            case ImportDateOrder.DayFirst when onlyMonthFirst:
            case ImportDateOrder.MonthFirst when onlyDayFirst:
                date = null;
                error = $"{text} is written {(onlyDayFirst ? "day" : "month")} first, but the other dates in this column are " +
                    $"written {(onlyDayFirst ? "month" : "day")} first. Check it, or write it as YYYY-MM-DD.";
                return false;
            case ImportDateOrder.Unsettled when first is >= 1 and <= 12 && second is >= 1 and <= 12 && first != second:
                date = null;
                error = $"{text} could be day first or month first, and this column's dates are written both ways. " +
                    "Write it as YYYY-MM-DD, for example 2018-05-23.";
                return false;
        }

        return order == ImportDateOrder.MonthFirst || (order == ImportDateOrder.Unsettled && onlyMonthFirst)
            ? TryCompose(y, a, b, text, out date, out error)
            : TryCompose(y, b, a, text, out date, out error);
    }

    private static bool TryCompose(string year, string month, string day, string text, out DateOnly? date, out string? error)
    {
        date = null;
        if (year.Length != 4)
        {
            error = $"{text} has a {year.Length}-digit year. Enter the year in full, for example 03/05/2018.";
            return false;
        }

        var y = int.Parse(year, CultureInfo.InvariantCulture);
        var m = int.Parse(month, CultureInfo.InvariantCulture);
        var d = int.Parse(day, CultureInfo.InvariantCulture);
        if (y < 1 || m is < 1 or > 12 || d < 1 || d > DateTime.DaysInMonth(y, m))
        {
            error = $"{text} is not a real date. {DateFormatMessage}";
            return false;
        }

        date = new DateOnly(y, m, d);
        error = null;
        return true;
    }

    [GeneratedRegex(@"^(?<a>\d{1,2})[/.\-](?<b>\d{1,2})[/.\-](?<y>\d{1,4})$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Numeric();

    [GeneratedRegex(@"^(?<y>\d{4})[/\-](?<m>\d{1,2})[/\-](?<d>\d{1,2})$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex YearFirst();
}

/// <summary>Which way a file writes its numeric dates; see <see cref="PupilImportCells.DetectDateOrder"/>.</summary>
internal enum ImportDateOrder
{
    /// <summary>DD/MM/YYYY, the template's order and the default.</summary>
    DayFirst,

    /// <summary>MM/DD/YYYY, as Google Forms writes it.</summary>
    MonthFirst,

    /// <summary>The evidence is too thin or too mixed to say: a date that reads both ways is refused.</summary>
    Unsettled,
}
