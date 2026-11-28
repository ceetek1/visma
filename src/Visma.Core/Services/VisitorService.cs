using Visma.Core.Common;
using Visma.Core.Entities;
using Visma.Core.Interfaces;

namespace Visma.Core.Services;

/// <summary>
/// Implements business logic for visitor registration and lookup.
/// All validation and duplicate checks live here so they are unit-testable
/// without a database or web server.
/// </summary>
public class VisitorService(IVisitorRepository visitors, TimeProvider clock) : IVisitorService
{
    /// <summary>
    /// Register a new visitor. Trims and normalises input, sets <c>CreatedAt</c> from
    /// the injected clock, and fails if the phone number is already registered.
    /// </summary>
    /// <param name="visitor">The visitor to register (all fields may be un-normalised).</param>
    /// <returns>
    /// <see cref="OperationResult{Visitor}.Success(Visitor)"/> with the registered visitor
    /// (including the generated <c>Id</c> and UTC <c>CreatedAt</c>), or
    /// <see cref="OperationResult{Visitor}.Failure(string)"/> with the exact message
    /// "A visitor with this phone number is already registered." if a duplicate phone exists.
    /// </returns>
    public async Task<OperationResult<Visitor>> RegisterAsync(Visitor visitor)
    {
        // Trim required fields
        visitor.FullName = visitor.FullName.Trim();

        // Normalise phone before any lookup or save
        visitor.Phone = PhoneNormalizer.Normalize(visitor.Phone);

        // Trim and lower-case e-mail; empty optional fields become null
        if (!string.IsNullOrWhiteSpace(visitor.Email))
        {
            visitor.Email = visitor.Email.Trim().ToLowerInvariant();
        }
        else
        {
            visitor.Email = null;
        }

        if (!string.IsNullOrWhiteSpace(visitor.Company))
        {
            visitor.Company = visitor.Company.Trim();
        }
        else
        {
            visitor.Company = null;
        }

        // Duplicate-phone check (repository normalises too, but we do it first)
        if (await visitors.PhoneExistsAsync(visitor.Phone))
        {
            return OperationResult<Visitor>.Failure(
                "A visitor with this phone number is already registered.");
        }

        // Set CreatedAt from the injected clock (UTC)
        visitor.CreatedAt = clock.GetUtcNow().UtcDateTime;

        // Persist
        await visitors.AddAsync(visitor);

        return OperationResult<Visitor>.Success(visitor);
    }

    /// <summary>
    /// Update an existing visitor's details. Keeps the original <c>CreatedAt</c>.
    /// Fails if the visitor is not found, or if the new phone belongs to a different visitor.
    /// </summary>
    /// <param name="visitor">The visitor with updated details (must have a valid <c>Id</c>).</param>
    /// <returns>
    /// <see cref="OperationResult{Visitor}.Success(Visitor)"/> with the updated visitor, or
    /// <see cref="OperationResult{Visitor}.Failure(string)"/> with "Visitor not found."
    /// or "Another visitor already uses this phone number.".
    /// </returns>
    public async Task<OperationResult<Visitor>> UpdateAsync(Visitor visitor)
    {
        // Load existing to verify it exists and preserve CreatedAt
        var existing = await visitors.GetByIdAsync(visitor.Id);
        if (existing is null)
        {
            return OperationResult<Visitor>.Failure("Visitor not found.");
        }

        // Trim and normalise like in RegisterAsync
        visitor.FullName = visitor.FullName.Trim();
        visitor.Phone = PhoneNormalizer.Normalize(visitor.Phone);

        if (!string.IsNullOrWhiteSpace(visitor.Email))
        {
            visitor.Email = visitor.Email.Trim().ToLowerInvariant();
        }
        else
        {
            visitor.Email = null;
        }

        if (!string.IsNullOrWhiteSpace(visitor.Company))
        {
            visitor.Company = visitor.Company.Trim();
        }
        else
        {
            visitor.Company = null;
        }

        // Phone clash with a DIFFERENT visitor
        if (await visitors.PhoneExistsAsync(visitor.Phone, excludeVisitorId: visitor.Id))
        {
            return OperationResult<Visitor>.Failure(
                "Another visitor already uses this phone number.");
        }

        // Preserve original CreatedAt
        visitor.CreatedAt = existing.CreatedAt;

        // Persist
        await visitors.UpdateAsync(visitor);

        return OperationResult<Visitor>.Success(visitor);
    }

    /// <summary>
    /// Returning-visitor lookup by exact phone number or e-mail address.
    /// </summary>
    /// <param name="phoneOrEmail">Phone (any format) or e-mail (case-insensitive).</param>
    /// <returns>The matching visitor, or <c>null</c> if not found or input is blank.</returns>
    public async Task<Visitor?> FindReturningVisitorAsync(string phoneOrEmail)
    {
        if (string.IsNullOrWhiteSpace(phoneOrEmail))
        {
            return null;
        }

        return await visitors.FindByPhoneOrEmailAsync(phoneOrEmail);
    }

    /// <summary>
    /// Search visitors by partial name, phone, e-mail or company.
    /// </summary>
    /// <param name="term">Search term; <c>null</c> or empty returns all visitors.</param>
    /// <returns>Read-only list of visitors ordered by name.</returns>
    public async Task<IReadOnlyList<Visitor>> SearchAsync(string? term)
    {
        return await visitors.SearchAsync(term);
    }

    /// <summary>
    /// Get visitor profile with their full visit history (visits include the host).
    /// </summary>
    /// <param name="id">Visitor ID.</param>
    /// <returns>The visitor with visits loaded, or <c>null</c> if not found.</returns>
    public async Task<Visitor?> GetDetailsAsync(int id)
    {
        return await visitors.GetWithVisitsAsync(id);
    }
}