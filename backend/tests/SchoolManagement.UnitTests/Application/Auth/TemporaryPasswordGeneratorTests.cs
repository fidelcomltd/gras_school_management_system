using SchoolManagement.Application.Auth;

namespace SchoolManagement.UnitTests.Application.Auth;

/// <summary>Tests <see cref="TemporaryPasswordGenerator"/>: six digits.</summary>
public sealed class TemporaryPasswordGeneratorTests
{
    [Fact]
    public void Generate_IsSixDigits()
    {
        for (var i = 0; i < 50; i++)
        {
            var password = TemporaryPasswordGenerator.Generate();

            password.Length.ShouldBe(6);
            password.All(char.IsAsciiDigit).ShouldBeTrue();
        }
    }

    [Fact]
    public void Generate_ProducesADifferentPasswordEachTime()
    {
        // Six digits can repeat by chance (one in a million per pair), so twenty draws, not two.
        var passwords = Enumerable.Range(0, 20).Select(_ => TemporaryPasswordGenerator.Generate()).ToHashSet();

        passwords.Count.ShouldBeGreaterThan(1);
    }
}
