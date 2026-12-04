using SchoolManagement.Application.Abstractions.Pupils;
using SchoolManagement.Application.Pupils.Import;
using SchoolManagement.Domain.Pupils;

namespace SchoolManagement.UnitTests.Application.Pupils;

/// <summary>Spec 6.5.13: forgiving about formatting, unforgiving about ambiguity.</summary>
public sealed class PupilImportCellsTests
{
    [Theory]
    [InlineData("03/05/2018")]
    [InlineData("3/5/2018")]
    [InlineData("03-05-2018")]
    [InlineData("03.05.2018")]
    [InlineData("2018-05-03")]
    [InlineData("2018/5/3")]
    public void TryDate_ReadsDayFirstAndIsoTextInADayFirstFile(string text)
    {
        PupilImportCells.TryDate(Text(text), ImportDateOrder.DayFirst, out var date, out var error).ShouldBeTrue();
        error.ShouldBeNull();
        date.ShouldBe(new DateOnly(2018, 5, 3));
    }

    // Google Forms writes MM-DD-YYYY and the school cannot change it.
    [Theory]
    [InlineData("05-03-2018")]
    [InlineData("5/3/2018")]
    [InlineData("2018-05-03")]
    public void TryDate_ReadsMonthFirstTextInAMonthFirstFile(string text)
    {
        PupilImportCells.TryDate(Text(text), ImportDateOrder.MonthFirst, out var date, out var error).ShouldBeTrue();
        error.ShouldBeNull();
        date.ShouldBe(new DateOnly(2018, 5, 3));
    }

    [Theory]
    [InlineData("05/23/2018", nameof(ImportDateOrder.DayFirst))]
    [InlineData("23-05-2018", nameof(ImportDateOrder.MonthFirst))]
    public void TryDate_RefusesADateWrittenTheOtherWayFromTheRestOfTheFile(string text, string order)
    {
        PupilImportCells.TryDate(Text(text), Enum.Parse<ImportDateOrder>(order), out var date, out var error).ShouldBeFalse();
        date.ShouldBeNull();
        error.ShouldNotBeNull();
        error.ShouldContain("other dates in this column");
    }

    [Theory]
    [InlineData(nameof(ImportDateOrder.MonthFirst), "05-23-2018", "06-24-2018", "03-04-2018", "2018-01-01")]
    [InlineData(nameof(ImportDateOrder.MonthFirst), "05-23-2018", "06-24-2018", "07-25-2018", "23-05-2018")]
    [InlineData(nameof(ImportDateOrder.DayFirst), "23/05/2018", "03/04/2018")]
    [InlineData(nameof(ImportDateOrder.DayFirst), "03-04-2018", "05/05/2018")]
    [InlineData(nameof(ImportDateOrder.DayFirst), "23/05/2018", "24/06/2018", "25/07/2018", "05/23/2018")]
    [InlineData(nameof(ImportDateOrder.Unsettled), "03/04/2018", "04/13/2018")] // one stray date flips nothing
    [InlineData(nameof(ImportDateOrder.Unsettled), "05-23-2018", "23-05-2018")]
    [InlineData(nameof(ImportDateOrder.Unsettled), "05-23-2018", "06-24-2018", "23-05-2018")]
    public void DetectDateOrder_NeedsClearEvidenceToReadMonthFirst(string expected, params string[] texts) =>
        PupilImportCells.DetectDateOrder(texts.Select(Text), []).ShouldBe(Enum.Parse<ImportDateOrder>(expected));

    [Fact]
    public void DetectDateOrder_AColumnWithNoEvidenceFollowsTheOtherColumn() =>
        PupilImportCells.DetectDateOrder([Text("09-01-2025")], [Text("05-23-2019"), Text("06-24-2019")])
            .ShouldBe(ImportDateOrder.MonthFirst);

    [Fact]
    public void DetectDateOrder_IgnoresTypedDatesSerialsAndShortYears() =>
        PupilImportCells.DetectDateOrder(
            [
                new ImportCell("05/23/2018", 43243, null),
                new ImportCell("05/23/2018", null, new DateTime(2018, 5, 23, 0, 0, 0, DateTimeKind.Unspecified)),
                Text("05/23/18"),
            ],
            []).ShouldBe(ImportDateOrder.DayFirst);

    [Fact]
    public void TryDate_WhenUnsettled_RefusesADateThatReadsBothWays()
    {
        PupilImportCells.TryDate(Text("03/05/2018"), ImportDateOrder.Unsettled, out var date, out var error).ShouldBeFalse();
        date.ShouldBeNull();
        error!.ShouldContain("YYYY-MM-DD");
    }

    [Theory]
    [InlineData("05/23/2018")]
    [InlineData("23/05/2018")]
    [InlineData("2018-05-23")]
    public void TryDate_WhenUnsettled_ReadsADateOnlyOneOrderFits(string text)
    {
        PupilImportCells.TryDate(Text(text), ImportDateOrder.Unsettled, out var date, out var error).ShouldBeTrue();
        error.ShouldBeNull();
        date.ShouldBe(new DateOnly(2018, 5, 23));
    }

    // 43223 is 3 May 2018 in Excel's 1900 date system.
    [Fact]
    public void TryDate_AcceptsAnExcelSerialTypedAsANumber()
    {
        PupilImportCells.TryDate(new ImportCell("43223", 43223, null), ImportDateOrder.DayFirst, out var date, out _).ShouldBeTrue();
        date.ShouldBe(new DateOnly(2018, 5, 3));
    }

    [Fact]
    public void TryDate_AcceptsADateFormattedCell()
    {
        PupilImportCells.TryDate(new ImportCell("2018-05-03", null, new DateTime(2018, 5, 3, 0, 0, 0, DateTimeKind.Unspecified)), ImportDateOrder.DayFirst, out var date, out _)
            .ShouldBeTrue();
        date.ShouldBe(new DateOnly(2018, 5, 3));
    }

    [Theory]
    [InlineData("03/05/18")]
    [InlineData("3/5/018")]
    public void TryDate_RefusesAShortYearRatherThanGuessing(string text)
    {
        PupilImportCells.TryDate(Text(text), ImportDateOrder.DayFirst, out var date, out var error).ShouldBeFalse();
        date.ShouldBeNull();
        error.ShouldNotBeNull();
        error.ShouldContain("year in full");
    }

    [Theory]
    [InlineData("31/02/2018")]
    [InlineData("13/13/2018")]
    [InlineData("May 3rd")]
    [InlineData("00/00/0000")]
    public void TryDate_RefusesTextThatIsNotARealDate(string text) =>
        PupilImportCells.TryDate(Text(text), ImportDateOrder.DayFirst, out _, out _).ShouldBeFalse();

    [Fact]
    public void TryDate_BlankIsNoDateAndNoError()
    {
        PupilImportCells.TryDate(ImportCell.Blank, ImportDateOrder.DayFirst, out var date, out var error).ShouldBeTrue();
        date.ShouldBeNull();
        error.ShouldBeNull();
    }

    // Spec 6.5.13: a blank health answer stays unanswered, never No.
    [Theory]
    [InlineData("", null)]
    [InlineData("Yes", true)]
    [InlineData("y", true)]
    [InlineData("NO", false)]
    [InlineData("false", false)]
    public void TryYesNo_ReadsAnswersAndKeepsBlankUnanswered(string text, bool? expected)
    {
        PupilImportCells.TryYesNo(Text(text), out var answer, out _).ShouldBeTrue();
        answer.ShouldBe(expected);
    }

    [Fact]
    public void TryYesNo_RefusesAnythingElse() =>
        PupilImportCells.TryYesNo(Text("maybe"), out _, out _).ShouldBeFalse();

    [Theory]
    [InlineData("F", PupilSex.Female)]
    [InlineData("male", PupilSex.Male)]
    public void TrySex_AcceptsLettersAndWords(string text, PupilSex expected)
    {
        PupilImportCells.TrySex(Text(text), out var sex, out _).ShouldBeTrue();
        sex.ShouldBe(expected);
    }

    [Theory]
    [InlineData("AB +", BloodGroup.AbPositive)]
    [InlineData("o-", BloodGroup.ONegative)]
    [InlineData("O positive", BloodGroup.OPositive)]
    [InlineData("O+ve", BloodGroup.OPositive)]
    [InlineData("0+", BloodGroup.OPositive)] // a zero typed for the letter O
    [InlineData("B neg", BloodGroup.BNegative)]
    [InlineData("Group A+", BloodGroup.APositive)]
    [InlineData("Blood group: O+", BloodGroup.OPositive)]
    [InlineData("O Rh+", BloodGroup.OPositive)]
    [InlineData("AB Rhesus negative", BloodGroup.AbNegative)]
    [InlineData("O−", BloodGroup.ONegative)] // a Unicode minus sign
    [InlineData("A–", BloodGroup.ANegative)] // an en dash
    public void BloodGroupOrBlank_ReadsTheWaysParentsWriteIt(string text, BloodGroup expected) =>
        PupilImportCells.BloodGroupOrBlank(Text(text)).ShouldBe(expected);

    [Theory]
    [InlineData("")]
    [InlineData("Don't know")]
    [InlineData("Not tested")]
    [InlineData("B")]
    public void BloodGroupOrBlank_LeavesAnythingElseBlank(string text) =>
        PupilImportCells.BloodGroupOrBlank(Text(text)).ShouldBeNull();

    [Theory]
    [InlineData("AA", Genotype.AA)]
    [InlineData("a s", Genotype.AS)]
    [InlineData("S-A", Genotype.AS)]
    [InlineData("C.S", Genotype.SC)]
    [InlineData("HbAS", Genotype.AS)]
    [InlineData("Hb SS", Genotype.SS)]
    [InlineData("A/C", Genotype.AC)]
    public void GenotypeOrBlank_ReadsEitherLetterOrder(string text, Genotype expected) =>
        PupilImportCells.GenotypeOrBlank(Text(text)).ShouldBe(expected);

    [Theory]
    [InlineData("")]
    [InlineData("AX")]
    [InlineData("Unknown")]
    public void GenotypeOrBlank_LeavesAnythingElseBlank(string text) =>
        PupilImportCells.GenotypeOrBlank(Text(text)).ShouldBeNull();

    [Theory]
    [InlineData("0803 123 4567", "08031234567")]
    [InlineData("0803-123-4567", "08031234567")]
    [InlineData("2348031234567", "+2348031234567")]
    [InlineData("+234 803 123 4567", "+2348031234567")]
    public void Phone_DropsSeparators(string text, string expected) =>
        PupilImportCells.Phone(Text(text)).ShouldBe(expected);

    // A phone typed into a General cell is stored as the number 8031234567: the leading zero is the spreadsheet's loss.
    [Fact]
    public void Phone_RestoresTheLeadingZeroANumberCellDropped() =>
        PupilImportCells.Phone(new ImportCell("8031234567", 8031234567, null)).ShouldBe("08031234567");

    [Fact]
    public void Phone_LeavesTenDigitTextAloneForThePhoneRuleToRefuse() =>
        PupilImportCells.Phone(Text("8031234567")).ShouldBe("8031234567");

    [Theory]
    [InlineData("Date of Birth", "dateofbirth")]
    [InlineData("date_of_birth", "dateofbirth")]
    [InlineData(" DateOfBirth ", "dateofbirth")]
    public void Key_MatchesHeadersWhateverTheirSpacingAndCase(string header, string expected) =>
        PupilImportColumns.Key(header).ShouldBe(expected);

    private static ImportCell Text(string text) => new(text, null, null);
}
