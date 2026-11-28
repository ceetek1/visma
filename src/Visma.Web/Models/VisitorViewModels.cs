using Visma.Core.Entities;
using Visma.Web.Models;

namespace Visma.Web.Models;

/// <summary>View model for the Visitors Index page (list with search).</summary>
public class VisitorsIndexViewModel
{
    /// <summary>The search term entered by the user.</summary>
    public string? SearchTerm { get; init; }

    /// <summary>The filtered list of visitors to display.</summary>
    public IReadOnlyList<Visitor> Visitors { get; init; } = [];

    /// <summary>Whether the search returned no results.</summary>
    public bool IsEmpty => Visitors.Count == 0;

    /// <summary>Whether a search was performed (term is not null/empty).</summary>
    public bool HasSearched => !string.IsNullOrWhiteSpace(SearchTerm);
}

/// <summary>View model for the Visitor Create/Edit forms.</summary>
public class VisitorFormViewModel
{
    /// <summary>The visitor ID (0 for Create).</summary>
    public int Id { get; set; }

    /// <summary>Visitor's full name (required).</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Phone number (required).</summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>Optional e-mail address.</summary>
    public string? Email { get; set; }

    /// <summary>Optional company/organisation.</summary>
    public string? Company { get; set; }

    /// <summary>Original CreatedAt (preserved on Edit).</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>ID of an existing visitor with the same phone (for duplicate-phone error linking).</summary>
    public int? DuplicateVisitorId { get; set; }

    /// <summary>Name of the existing visitor with the same phone.</summary>
    public string? DuplicateVisitorName { get; set; }
}

/// <summary>View model for the Visitor Details page.</summary>
public class VisitorDetailsViewModel
{
    /// <summary>The visitor with their visits loaded.</summary>
    public Visitor Visitor { get; init; } = null!;

    /// <summary>Whether the visitor has any visits.</summary>
    public bool HasVisits => Visitor.Visits.Count > 0;
}

/// <summary>View model for the returning-visitor lookup (Find) page.</summary>
public class VisitorFindViewModel
{
    /// <summary>The search term (phone or e-mail).</summary>
    public string? Term { get; set; }
}