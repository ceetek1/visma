using Microsoft.AspNetCore.Mvc;
using Visma.Core.Entities;
using Visma.Core.Services;
using Visma.Web.Models;

namespace Visma.Web.Controllers;

/// <summary>
/// Host (staff) directory management (Increment 1, Person 2).
/// Thin controller: reads input, calls IHostService, chooses view/redirect.
/// </summary>
public class HostsController(IHostService hosts) : Controller
{
    /// <summary>
    /// GET /Hosts
    /// Host directory list with Edit and Deactivate/Reactivate actions.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var results = await hosts.GetAllAsync();

        var model = new HostsIndexViewModel
        {
            Hosts = results
        };

        ViewData["Title"] = "Hosts";
        return View(model);
    }

    /// <summary>
    /// GET /Hosts/Create
    /// Add a new host to the directory.
    /// </summary>
    public IActionResult Create()
    {
        var model = new HostFormViewModel
        {
            IsActive = true // new hosts start active
        };

        ViewData["Title"] = "Add host";
        return View(model);
    }

    /// <summary>
    /// POST /Hosts/Create
    /// Creates a new host.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HostFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Add host";
            return View(model);
        }

        var host = new Visma.Core.Entities.Host
        {
            FullName = model.FullName,
            Department = model.Department,
            Email = model.Email,
            Phone = model.Phone,
            IsActive = true // new hosts start active
        };

        var result = await hosts.CreateAsync(host);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            ViewData["Title"] = "Add host";
            return View(model);
        }

        TempData["Success"] = $"Added {result.Value!.FullName} to the directory.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// GET /Hosts/Edit/{id}
    /// Edit an existing host's details.
    /// </summary>
    public async Task<IActionResult> Edit(int id)
    {
        var host = await hosts.GetByIdAsync(id);
        if (host is null)
        {
            return NotFound();
        }

        var model = new HostFormViewModel
        {
            Id = host.Id,
            FullName = host.FullName,
            Department = host.Department,
            Email = host.Email,
            Phone = host.Phone,
            IsActive = host.IsActive
        };

        ViewData["Title"] = "Edit host";
        return View(model);
    }

    /// <summary>
    /// POST /Hosts/Edit/{id}
    /// Updates a host's details. Does not change IsActive.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HostFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Edit host";
            return View(model);
        }

        var host = new Visma.Core.Entities.Host
        {
            Id = model.Id,
            FullName = model.FullName,
            Department = model.Department,
            Email = model.Email,
            Phone = model.Phone,
            IsActive = model.IsActive // IsActive is not changed here; use ToggleActive
        };

        var result = await hosts.UpdateAsync(host);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            ViewData["Title"] = "Edit host";
            return View(model);
        }

        TempData["Success"] = $"Saved changes to {result.Value!.FullName}.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// POST /Hosts/ToggleActive/{id}
    /// Activates or deactivates a host. Never a GET link (changes data).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var host = await hosts.GetByIdAsync(id);
        if (host is null)
        {
            return NotFound();
        }

        var newStatus = !host.IsActive;
        var result = await hosts.SetActiveAsync(id, newStatus);

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        if (newStatus)
        {
            TempData["Success"] = $"Reactivated {result.Value!.FullName}.";
        }
        else
        {
            TempData["Success"] = $"Deactivated {result.Value!.FullName}. They no longer appear at check-in.";
        }

        return RedirectToAction(nameof(Index));
    }
}