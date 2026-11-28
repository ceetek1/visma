using Visma.Core.Entities;

namespace Visma.Web.Models;

/// <summary>View model for the Hosts Index page (directory list).</summary>
public class HostsIndexViewModel
{
    /// <summary>The list of hosts to display.</summary>
    public IReadOnlyList<Visma.Core.Entities.Host> Hosts { get; init; } = [];

    /// <summary>Whether the list is empty.</summary>
    public bool IsEmpty => Hosts.Count == 0;
}

/// <summary>View model for the Host Create/Edit forms.</summary>
public class HostFormViewModel
{
    /// <summary>The host ID (0 for Create).</summary>
    public int Id { get; set; }

    /// <summary>Host's full name (required).</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Department (required).</summary>
    public string Department { get; set; } = string.Empty;

    /// <summary>Optional work e-mail.</summary>
    public string? Email { get; set; }

    /// <summary>Optional phone / extension.</summary>
    public string? Phone { get; set; }

    /// <summary>Whether the host is active (shown on edit page).</summary>
    public bool IsActive { get; set; }
}