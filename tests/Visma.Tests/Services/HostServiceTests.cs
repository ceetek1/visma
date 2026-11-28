using Visma.Core.Entities;
using Visma.Core.Services;
using Visma.Data.Repositories;
using Visma.Tests.Infrastructure;

namespace Visma.Tests.Services;

/// <summary>
/// Unit tests for <see cref="HostService"/>: the host directory rules (FR-08 to FR-10).
/// TC-U25..TC-U28.
///
/// The service is the unit under test. Its repository runs on a throw-away in-memory SQLite
/// database (<see cref="TestDbFactory"/>).
/// </summary>
[Trait("Level", "Unit")]
public class HostServiceTests
{
    /// <summary>A service wired to one test database with a known host in it.</summary>
    private sealed class Rig : IDisposable
    {
        public TestDbFactory Db { get; } = new();
        public HostService Service { get; }
        public Host ExistingHost { get; }

        public Rig()
        {
            Service = new HostService(new HostRepository(Db.Context));
            ExistingHost = AddHost("Dr. Chinedu Eze", "ICT", "chinedu@unilag.edu.ng", "08031234567", true);
        }

        public Host AddHost(string name, string dept, string? email = null, string? phone = null, bool active = true)
        {
            var host = new Host
            {
                FullName = name,
                Department = dept,
                Email = email,
                Phone = phone,
                IsActive = active
            };
            new HostRepository(Db.Context).AddAsync(host).GetAwaiter().GetResult();
            return host;
        }

        public void Dispose() => Db.Dispose();
    }

    // TC-U25 (FR-08): Create host
    [Fact]
    public async Task Create_Host_SuccessIsActiveTrue()
    {
        using var rig = new Rig();

        var host = new Host
        {
            FullName = "  New Host  ",
            Department = "  HR  ",
            Email = "  new@host.com  ",
            Phone = "  08055554444  "
        };

        var result = await rig.Service.CreateAsync(host);

        Assert.True(result.Succeeded, result.Error);
        var h = result.Value!;
        Assert.True(h.Id > 0);
        Assert.Equal("New Host", h.FullName);
        Assert.Equal("HR", h.Department);
        Assert.Equal("new@host.com", h.Email);
        Assert.Equal("08055554444", h.Phone);
        Assert.True(h.IsActive); // new hosts start active
    }

    // TC-U26 (FR-10): Deactivate host, then GetActiveAsync
    [Fact]
    public async Task SetActive_Deactivate_HostAbsentFromActiveListPresentInAll()
    {
        using var rig = new Rig();

        // Deactivate the existing host
        var result = await rig.Service.SetActiveAsync(rig.ExistingHost.Id, false);

        Assert.True(result.Succeeded, result.Error);
        Assert.False(result.Value!.IsActive);

        // GetActiveAsync should not include it
        var activeHosts = await rig.Service.GetActiveAsync();
        Assert.DoesNotContain(activeHosts, h => h.Id == rig.ExistingHost.Id);

        // GetAllAsync should still include it
        var allHosts = await rig.Service.GetAllAsync();
        Assert.Contains(allHosts, h => h.Id == rig.ExistingHost.Id);
    }

    // TC-U27 (FR-10): SetActiveAsync unknown id
    [Fact]
    public async Task SetActive_UnknownId_FailsWithExactMessage()
    {
        using var rig = new Rig();

        var result = await rig.Service.SetActiveAsync(9999, false);

        Assert.False(result.Succeeded);
        Assert.Equal("Host not found.", result.Error);
    }

    // TC-U28 (FR-09, FR-10): UpdateAsync doesn't change IsActive
    [Fact]
    public async Task Update_HostDoesNotChangeIsActive_InactiveStaysInactive()
    {
        using var rig = new Rig();

        // First deactivate the host
        await rig.Service.SetActiveAsync(rig.ExistingHost.Id, false);

        // Now update using a fresh context (simulating a new request)
        var freshContext = rig.Db.NewContext();
        var repo = new HostRepository(freshContext);
        var existing = await repo.GetByIdAsync(rig.ExistingHost.Id);
        Assert.NotNull(existing);

        existing!.FullName = "Updated Name";
        existing.Department = "Updated Dept";
        // IsActive should remain false

        var service = new HostService(repo);
        var result = await service.UpdateAsync(existing);

        Assert.True(result.Succeeded, result.Error);
        var h = result.Value!;
        Assert.Equal("Updated Name", h.FullName);
        Assert.Equal("Updated Dept", h.Department);
        Assert.False(h.IsActive); // still inactive
    }
}