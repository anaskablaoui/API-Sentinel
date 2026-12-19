using APiSentinel.Data;
using APiSentinel.Models;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Controllers;

public sealed class EnvironmentsController(ApiMonitoringContext context) : OrganizationScopedController
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var environments = await context.Environments.Where(x => x.Project.OrganizationId == organizationId).Include(x => x.Project).ToListAsync(cancellationToken);
        return View("~/Views/AppEnvironment/Index.cshtml", environments);
    }

    public async Task<IActionResult> Details(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return NotFound();
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var environment = await context.Environments.Where(x => x.Id == id && x.Project.OrganizationId == organizationId).Include(x => x.Project).SingleOrDefaultAsync(cancellationToken);
        return environment is null ? NotFound() : View(environment);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int projectId, EnvironmentInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        if (!ModelState.IsValid) return View(input);
        if (!await context.Projects.AnyAsync(x => x.Id == projectId && x.OrganizationId == organizationId, cancellationToken)) return NotFound();
        context.Environments.Add(new AppEnvironment { ProjectId = projectId, Name = input.Name, Variables = input.Variables });
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EnvironmentInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var environment = await context.Environments.Where(x => x.Id == id && x.Project.OrganizationId == organizationId).SingleOrDefaultAsync(cancellationToken);
        if (environment is null) return NotFound();
        if (!ModelState.IsValid) return View(environment);
        environment.Name = input.Name; environment.Variables = input.Variables;
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var environment = await context.Environments.Where(x => x.Id == id && x.Project.OrganizationId == organizationId).SingleOrDefaultAsync(cancellationToken);
        if (environment is null) return NotFound();
        context.Environments.Remove(environment); await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
