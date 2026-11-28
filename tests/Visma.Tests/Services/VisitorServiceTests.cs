using Visma.Core.Entities;
using Visma.Core.Services;
using Visma.Data.Repositories;
using Visma.Tests.Infrastructure;

namespace Visma.Tests.Services;

/// <summary>
/// Unit tests for <see cref="VisitorService"/>: the visitor registration and update rules (FR-01 to FR-07).
/// TC-U20..TC-U24.
///
/// The service is the unit under test. Its repository runs on a throw-away in-memory SQLite
/// database (<see cref="TestDbFactory"/>) so constraints are enforced. Time comes from
/// <see cref="FakeClock"/>, so CreatedAt is exact and deterministic.
/// </summary>
[Trait("Level", "Unit")]
public class VisitorServiceTests
{
    private static readonly DateTime Nine = new(2026, 11, 26, 9, 0, 0, DateTimeKind.Utc);

    /// <summary>A service wired to one test database with a known visitor in it.</summary>
    private sealed class Rig : IDisposable
    {
        public TestDbFactory Db { get; } = new();
        public FakeClock Clock { get; }
        public VisitorService Service { get; }
        public Visitor ExistingVisitor { get; }

        public Rig(TimeProvider? clock = null)
        {
            Clock = clock as FakeClock ?? new FakeClock(Nine);
            Service = new VisitorService(new VisitorRepository(Db.Context), clock ?? Clock);
            ExistingVisitor = AddVisitor("Ada Okafor", "08031234567", "ada@example.com", "Acme Corp");
        }

        public Visitor AddVisitor(string name, string phone, string? email = null, string? company = null)
        {
            var visitor = new Visitor
            {
                FullName = name,
                Phone = phone,
                Email = email,
                Company = company,
                CreatedAt = Clock.GetUtcNow().UtcDateTime // use the clock like RegisterAsync does
            };
            new VisitorRepository(Db.Context).AddAsync(visitor).GetAwaiter().GetResult();
            return visitor;
        }

        public void Dispose() => Db.Dispose();
    }

    // TC-U20 (FR-01, NFR-07, NFR-08): Register valid visitor with FakeClock
    [Fact]
    public async Task Register_ValidVisitor_SuccessWithClockTimeNormalisedPhoneAndLowerCaseEmail()
    {
        using var rig = new Rig();

        var visitor = new Visitor
        {
            FullName = "  John Doe  ",
            Phone = " 0805 123 4567 ",
            Email = "  JOHN@EXAMPLE.COM ",
            Company = "  Test Ltd  "
        };

        var result = await rig.Service.RegisterAsync(visitor);

        Assert.True(result.Succeeded, result.Error);
        var v = result.Value!;
        Assert.True(v.Id > 0);
        Assert.Equal("John Doe", v.FullName);
        Assert.Equal("08051234567", v.Phone);
        Assert.Equal("john@example.com", v.Email);
        Assert.Equal("Test Ltd", v.Company);
        Assert.Equal(Nine, v.CreatedAt); // from FakeClock
    }

    // TC-U21 (FR-03): Register phone that exists in another format
    [Fact]
    public async Task Register_DuplicatePhoneDifferentFormat_FailsWithExactMessage()
    {
        using var rig = new Rig();

        // Existing visitor has phone "08031234567"
        var duplicate = new Visitor
        {
            FullName = "Someone Else",
            Phone = "0803-123-4567", // different format, same digits
            Email = "other@example.com"
        };

        var result = await rig.Service.RegisterAsync(duplicate);

        Assert.False(result.Succeeded);
        Assert.Equal("A visitor with this phone number is already registered.", result.Error);
    }

    // TC-U22 (FR-03, FR-06): Update visitor to another visitor's phone
    [Fact]
    public async Task Update_ChangePhoneToAnotherVisitorsPhone_FailsWithExactMessage()
    {
        using var rig = new Rig();

        // Add a second visitor
        var second = rig.AddVisitor("Ibrahim Musa", "08129876543", "ibrahim@example.com");

        // Try to update the first visitor to use the second's phone
        var update = new Visitor
        {
            Id = rig.ExistingVisitor.Id,
            FullName = "Ada Okafor",
            Phone = "08129876543", // Ibrahim's phone
            Email = "ada@example.com",
            Company = "Acme Corp"
        };

        var result = await rig.Service.UpdateAsync(update);

        Assert.False(result.Succeeded);
        Assert.Equal("Another visitor already uses this phone number.", result.Error);
    }

    // TC-U23 (FR-06): Update own record keeping the same phone
    [Fact]
    public async Task Update_KeepSamePhone_Succeeds()
    {
        using var rig = new Rig();

        // Simulate a new web request: fetch from DB, modify, save
        var freshContext = rig.Db.NewContext();
        var repo = new VisitorRepository(freshContext);
        var existing = await repo.GetByIdAsync(rig.ExistingVisitor.Id);
        Assert.NotNull(existing);

        existing!.FullName = "Ada Okafor-Updated";
        existing.Email = "ada.new@example.com";
        existing.Company = "New Corp";
        // Phone stays the same

        var service = new VisitorService(repo, rig.Clock);
        var result = await service.UpdateAsync(existing);

        Assert.True(result.Succeeded, result.Error);
        var v = result.Value!;
        Assert.Equal("Ada Okafor-Updated", v.FullName);
        Assert.Equal("08031234567", v.Phone);
        Assert.Equal("ada.new@example.com", v.Email);
        Assert.Equal("New Corp", v.Company);
        Assert.Equal(Nine, v.CreatedAt); // CreatedAt preserved
    }

    // TC-U24 (FR-06): Update unknown id
    [Fact]
    public async Task Update_UnknownId_FailsWithExactMessage()
    {
        using var rig = new Rig();

        var update = new Visitor
        {
            Id = 9999, // doesn't exist
            FullName = "Ghost",
            Phone = "08000000000",
            Email = "ghost@example.com"
        };

        var result = await rig.Service.UpdateAsync(update);

        Assert.False(result.Succeeded);
        Assert.Equal("Visitor not found.", result.Error);
    }
}