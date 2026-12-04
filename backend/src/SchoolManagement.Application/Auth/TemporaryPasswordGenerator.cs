using System.Security.Cryptography;
using SchoolManagement.Domain.Auth;

namespace SchoolManagement.Application.Auth;

/// <summary>
/// Generates a random temporary password for the bootstrap seam (spec 6.1.6) and an admin's creation or forced reset.
/// Digits only (project lead, 2026-09-30): it is read out or copied by hand to the new admin, and a string of digits
/// survives that where mixed-case letters did not. Spec 6.1.11's letter rule is not needed here: a temporary password
/// only signs in to the change-password screen, and the password the admin chooses there meets the full rule.
/// Six digits (project lead, 2026-12-03): twelve was too long to read out. ACCEPTED RISK: about 20 bits, and the password
/// stays valid until the admin changes it (no expiry), so an account left unclaimed can be guessed online, behind a
/// lockout of <see cref="AuthPolicy.LockoutFailureThreshold"/> failures per <see cref="AuthPolicy.LockoutWindow"/>
/// (roughly a million guesses for 480 a day). Whoever guesses it sets the account's password. Hand it over promptly.
/// </summary>
public static class TemporaryPasswordGenerator
{
    /// <summary>Length of a generated password. Shorter than <see cref="AuthPolicy.PasswordMinLength"/>, which binds only a chosen password.</summary>
    public const int GeneratedLength = 6;

    /// <summary>Generates <see cref="GeneratedLength"/> uniformly random digits.</summary>
    public static string Generate()
    {
        var characters = new char[GeneratedLength];
        for (var index = 0; index < GeneratedLength; index++)
        {
            characters[index] = (char)('0' + RandomNumberGenerator.GetInt32(10));
        }

        return new string(characters);
    }
}
