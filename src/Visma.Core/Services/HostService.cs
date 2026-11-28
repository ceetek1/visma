using Visma.Core.Common;
using Visma.Core.Entities;
using Visma.Core.Interfaces;

namespace Visma.Core.Services;

/// <summary>
/// Implements business logic for the host (staff) directory.
/// Hosts are never deleted, only deactivated so visit history stays intact.
/// </summary>
public class HostService(IHostRepository hosts) : IHostService
{
    /// <summary>
    /// Get all hosts (active and inactive), ordered by department then name.
    /// </summary>
    public Task<IReadOnlyList<Host>> GetAllAsync() => hosts.GetAllAsync();

    /// <summary>
    /// Get only active hosts (for the check-in dropdown).
    /// </summary>
    public Task<IReadOnlyList<Host>> GetActiveAsync() => hosts.GetActiveAsync();

    /// <summary>
    /// Get one host by ID, or null if not found.
    /// </summary>
    public Task<Host?> GetByIdAsync(int id) => hosts.GetByIdAsync(id);

    /// <summary>
    /// Add a new host to the directory. Trims fields and sets IsActive = true.
    /// </summary>
    /// <param name="host">The host to add (fields may be untrimmed).</param>
    /// <returns>Success with the added host (including generated Id), never fails.</returns>
    public async Task<OperationResult<Host>> CreateAsync(Host host)
    {
        // Trim required fields
        host.FullName = host.FullName.Trim();
        host.Department = host.Department.Trim();

        // Trim optional fields; empty becomes null
        if (!string.IsNullOrWhiteSpace(host.Email))
        {
            host.Email = host.Email.Trim();
        }
        else
        {
            host.Email = null;
        }

        if (!string.IsNullOrWhiteSpace(host.Phone))
        {
            host.Phone = host.Phone.Trim();
        }
        else
        {
            host.Phone = null;
        }

        // New hosts start active
        host.IsActive = true;

        await hosts.AddAsync(host);
        return OperationResult<Host>.Success(host);
    }

    /// <summary>
    /// Update an existing host's details. Does NOT change IsActive (use SetActiveAsync for that).
    /// Fails if the host is not found.
    /// </summary>
    /// <param name="host">The host with updated details (must have a valid Id).</param>
    /// <returns>
    /// Success with the updated host, or Failure("Host not found.") if not found.
    /// </returns>
    public async Task<OperationResult<Host>> UpdateAsync(Host host)
    {
        var existing = await hosts.GetByIdAsync(host.Id);
        if (existing is null)
        {
            return OperationResult<Host>.Failure("Host not found.");
        }

        // Copy editable fields (but NOT IsActive - that's done via SetActiveAsync)
        existing.FullName = host.FullName.Trim();
        existing.Department = host.Department.Trim();

        if (!string.IsNullOrWhiteSpace(host.Email))
        {
            existing.Email = host.Email.Trim();
        }
        else
        {
            existing.Email = null;
        }

        if (!string.IsNullOrWhiteSpace(host.Phone))
        {
            existing.Phone = host.Phone.Trim();
        }
        else
        {
            existing.Phone = null;
        }

        // IsActive is intentionally NOT changed here - use SetActiveAsync

        await hosts.UpdateAsync(existing);
        return OperationResult<Host>.Success(existing);
    }

    /// <summary>
    /// Activate or deactivate a host. Hosts are never deleted.
    /// Deactivated hosts no longer appear in the check-in dropdown but remain in visit history.
    /// </summary>
    /// <param name="hostId">The host to update.</param>
    /// <param name="isActive">True to activate, false to deactivate.</param>
    /// <returns>
    /// Success with the updated host, or Failure("Host not found.") if not found.
    /// </returns>
    public async Task<OperationResult<Host>> SetActiveAsync(int hostId, bool isActive)
    {
        var host = await hosts.GetByIdAsync(hostId);
        if (host is null)
        {
            return OperationResult<Host>.Failure("Host not found.");
        }

        host.IsActive = isActive;
        await hosts.UpdateAsync(host);
        return OperationResult<Host>.Success(host);
    }
}