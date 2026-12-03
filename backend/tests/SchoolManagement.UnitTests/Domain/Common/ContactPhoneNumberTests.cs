using SchoolManagement.Domain.Common;

namespace SchoolManagement.UnitTests.Domain.Common;

/// <summary>Tests <see cref="ContactPhoneNumber"/>: a parent's number, which may be foreign.</summary>
public sealed class ContactPhoneNumberTests
{
    [Theory]
    [InlineData("08012345678", "+2348012345678")] // Nigerian numbers are stored exactly as before.
    [InlineData("0801 234 5678", "+2348012345678")]
    [InlineData("2348012345678", "+2348012345678")]
    [InlineData("+44 7911 123456", "+447911123456")]
    [InlineData("+44\u00A07911\u00A0123456", "+447911123456")] // pasted with non-breaking spaces
    [InlineData("(+1) 555-123-4567", "+15551234567")]
    [InlineData("00447911123456", "+447911123456")]
    [InlineData("447911123456", "+447911123456")]
    public void TryNormalize_AcceptsNigerianAndForeignNumbers(string raw, string expected)
    {
        ContactPhoneNumber.TryNormalize(raw, out var normalized).ShouldBeTrue();
        normalized.ShouldBe(expected);
    }

    [Theory]
    [InlineData("0801234567")] // A Nigerian number one digit short.
    [InlineData("+234801234567")] // +234 is still held to the Nigerian length.
    [InlineData("8012345678")] // Ten digits with no country code: not dialable as written.
    [InlineData("+1234567")] // Under eight digits.
    [InlineData("+1234567890123456")] // Over fifteen.
    [InlineData("+0447911123456")]
    [InlineData("call my office")]
    [InlineData("")]
    [InlineData(null)]
    public void TryNormalize_RefusesWhatCannotBeDialled(string? raw)
    {
        ContactPhoneNumber.TryNormalize(raw, out var normalized).ShouldBeFalse();
        normalized.ShouldBe(string.Empty);
    }
}
