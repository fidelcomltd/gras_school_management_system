using SchoolManagement.Application.Pupils.Records;
using SchoolManagement.Domain.Pupils;

namespace SchoolManagement.UnitTests.Application.Pupils;

/// <summary>Tests the chased set of <see cref="AdmissionCompleteness"/>.</summary>
public sealed class AdmissionCompletenessTests
{
    // Project lead, 2026-12-04: many parents do not know them, so a blank must not count against the record.
    [Fact]
    public void ChasedPercent_IgnoresBloodGroupAndGenotype()
    {
        var withoutThem = Health(bloodGroup: null, genotype: null);
        var withThem = Health(BloodGroup.OPositive, Genotype.AA);

        AdmissionCompleteness.ChasedPercent(Inputs(withoutThem)).ShouldBe(AdmissionCompleteness.ChasedPercent(Inputs(withThem)));
    }

    private static ChasedInputs Inputs(PupilHealth health) =>
        new(HasPhoto: true, PreviousSchool: "Bright Stars", OtherInformation: null, PickupCount: 1, health, []);

    private static PupilHealth Health(BloodGroup? bloodGroup, Genotype? genotype)
    {
        var health = PupilHealth.Create(Guid.NewGuid());
        health.Apply(false, null, false, null, false, null, null, "St Mary's Hospital", null, bloodGroup, genotype).IsSuccess.ShouldBeTrue();
        return health;
    }
}
