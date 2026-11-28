using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Visma.Core.Entities;
using Visma.Core.Services;
using Visma.Web.Infrastructure;
using Visma.Web.Models;

namespace Visma.Web.Controllers;

/// <summary>
/// Visitor registration, search, and returning-visitor lookup (Increment 1, Person 2).
/// Thin controller: reads input, calls IVisitorService, chooses view/redirect.
/// </summary>
public class VisitorsController(
    IVisitorService visitors,
    TimeProvider clock) : Controller
{
    /// <summary>
    /// GET /Visitors?q=...
    /// Visitors list with search. Empty states handled in the view.
    /// </summary>
    public async Task<IActionResult> Index(string? q)
    {
        var results = await visitors.SearchAsync(q);

        var model = new VisitorsIndexViewModel
        {
            SearchTerm = q,
            Visitors = results
        };

        ViewData["Title"] = "Visitors";
        return View(model);
    }

    /// <summary>
    /// GET /Visitors/Find
    /// Returning-visitor lookup page (fast path for the front desk).
    /// </summary>
    public IActionResult Find()
    {
        ViewData["Title"] = "Find returning visitor";
        return View(new VisitorFindViewModel());
    }

    /// <summary>
    /// POST /Visitors/Find
    /// Looks up a visitor by phone or e-mail. Found → Details with welcome message.
    /// Not found → Create pre-filled with the term.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Find(VisitorFindViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Term))
        {
            ModelState.AddModelError(nameof(model.Term), "Enter a phone number or e-mail address.");
            return View(model);
        }

        var visitor = await visitors.FindReturningVisitorAsync(model.Term!);

        if (visitor is not null)
        {
            TempData["Success"] = $"Welcome back, {visitor.FullName}.";
            return RedirectToAction(nameof(Details), new { id = visitor.Id });
        }

        // Not found: redirect to Create, pre-filling phone or email
        var term = model.Term.Trim();
        var isEmail = term.Contains('@');

        if (isEmail)
        {
            TempData["Error"] = "No visitor with that phone or e-mail. Register them below.";
            return RedirectToAction(nameof(Create), new { email = term });
        }
        else
        {
            TempData["Error"] = "No visitor with that phone or e-mail. Register them below.";
            return RedirectToAction(nameof(Create), new { phone = term });
        }
    }

    /// <summary>
    /// GET /Visitors/Create?phone=...&email=...
    /// Register a new visitor. Query parameters pre-fill the form (from Person 3's Check in page).
    /// </summary>
    public IActionResult Create(string? phone, string? email)
    {
        var model = new VisitorFormViewModel
        {
            Phone = phone ?? string.Empty,
            Email = email
        };

        ViewData["Title"] = "Register visitor";
        return View(model);
    }

    /// <summary>
    /// POST /Visitors/Create
    /// Registers a new visitor. On duplicate phone, re-shows form with error and link to existing record.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VisitorFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Register visitor";
            return View(model);
        }

        var visitor = new Visitor
        {
            FullName = model.FullName,
            Phone = model.Phone,
            Email = model.Email,
            Company = model.Company
        };

        var result = await visitors.RegisterAsync(visitor);

        if (!result.Succeeded)
        {
            // Duplicate phone: find the existing visitor to link to their record
            var existing = await visitors.FindReturningVisitorAsync(model.Phone);
            if (existing is not null)
            {
                model.DuplicateVisitorId = existing.Id;
                model.DuplicateVisitorName = existing.FullName;
            }

            ModelState.AddModelError(string.Empty, result.Error!);
            ViewData["Title"] = "Register visitor";
            return View(model);
        }

        TempData["Success"] = $"Registered {result.Value!.FullName}.";
        return RedirectToAction(nameof(Details), new { id = result.Value.Id });
    }

    /// <summary>
    /// GET /Visitors/Edit/{id}
    /// Edit an existing visitor's details.
    /// </summary>
    public async Task<IActionResult> Edit(int id)
    {
        var visitor = await visitors.GetDetailsAsync(id);
        if (visitor is null)
        {
            return NotFound();
        }

        var model = new VisitorFormViewModel
        {
            Id = visitor.Id,
            FullName = visitor.FullName,
            Phone = visitor.Phone,
            Email = visitor.Email,
            Company = visitor.Company,
            CreatedAt = visitor.CreatedAt
        };

        ViewData["Title"] = "Edit visitor";
        return View(model);
    }

    /// <summary>
    /// POST /Visitors/Edit/{id}
    /// Updates a visitor. On phone clash with another visitor, shows error.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VisitorFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Edit visitor";
            return View(model);
        }

        var visitor = new Visitor
        {
            Id = model.Id,
            FullName = model.FullName,
            Phone = model.Phone,
            Email = model.Email,
            Company = model.Company,
            CreatedAt = model.CreatedAt ?? clock.GetUtcNow().UtcDateTime
        };

        var result = await visitors.UpdateAsync(visitor);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            ViewData["Title"] = "Edit visitor";
            return View(model);
        }

        TempData["Success"] = $"Saved changes to {result.Value!.FullName}.";
        return RedirectToAction(nameof(Details), new { id = result.Value.Id });
    }

    /// <summary>
    /// GET /Visitors/Details/{id}
    /// Visitor profile with visit history.
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        var visitor = await visitors.GetDetailsAsync(id);
        if (visitor is null)
        {
            return NotFound();
        }

        var model = new VisitorDetailsViewModel
        {
            Visitor = visitor
        };

        ViewData["Title"] = visitor.FullName;
        return View(model);
    }
}