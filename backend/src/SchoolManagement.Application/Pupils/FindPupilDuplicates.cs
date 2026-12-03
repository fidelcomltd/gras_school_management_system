using FluentValidation;
using SchoolManagement.Application.Abstractions.Messaging;
using SchoolManagement.Domain.Common;
using SchoolManagement.Domain.Pupils;

namespace SchoolManagement.Application.Pupils;

/// <summary>
/// <c>GET /api/v1/pupils/duplicates</c> (spec 6.5.11 step 1): "Duplicate detection runs... matching
/// on surname plus first name plus date of birth." Gated <c>pupil.create</c>, not <c>pupil.view</c> —
/// this is an admission-flow lookup, not a register read, and <c>pupil.create</c> is not scopable
/// (spec 4.4.4), so this route needs no arm-scope handling at all.
/// </summary>
/// <param name="Surname">Exact match, case-insensitive.</param>
/// <param name="FirstName">Exact match, case-insensitive.</param>
/// <param name="DateOfBirth">Exact match.</param>
/// <param name="ContactPhone">Optional; either Nigerian form, or a number abroad with its country code. Surname plus any contact phone also matches (spec 6.5.11).</param>
public sealed record FindPupilDuplicatesQuery(string Surname, string FirstName, DateOnly DateOfBirth, string? ContactPhone = null)
    : IQuery<Result<IReadOnlyList<PupilDto>>>;

/// <summary>Validates <see cref="FindPupilDuplicatesQuery"/>.</summary>
internal sealed class FindPupilDuplicatesQueryValidator : AbstractValidator<FindPupilDuplicatesQuery>
{
    public FindPupilDuplicatesQueryValidator()
    {
        RuleFor(query => query.Surname).NotEmpty().MaximumLength(Pupil.NameMaxLength);
        RuleFor(query => query.FirstName).NotEmpty().MaximumLength(Pupil.NameMaxLength);
        RuleFor(query => query.ContactPhone)
            .Must(phone => ContactPhoneNumber.TryNormalize(phone, out _))
            .When(query => !string.IsNullOrWhiteSpace(query.ContactPhone))
            .WithMessage("contactPhone must be a Nigerian number, or a number abroad with its country code.");
    }
}
