using APiSentinel.Data;
using APiSentinel.Models;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Controllers;

public sealed class APIsController(ApiMonitoringContext context) : OrganizationScopedController
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var apis = await context.Apis.Where(x => x.OrganizationId == organizationId).Include(x => x.Project).Include(x => x.Apiendpoints).ToListAsync(cancellationToken);
        return View("~/Views/Api/Index.cshtml", apis);
    }

    public async Task<IActionResult> Details(int? id, CancellationToken cancellationToken)
    {
        if (id is null) return NotFound();
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var api = await context.Apis.Where(x => x.Id == id && x.OrganizationId == organizationId).Include(x => x.Project).Include(x => x.Apiendpoints).SingleOrDefaultAsync(cancellationToken);
        return api is null ? NotFound() : View("~/Views/Api/Details.cshtml", api);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ApiInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        if (!ModelState.IsValid) return View(input);
        if (input.ProjectId is not null && !await context.Projects.AnyAsync(x => x.Id == input.ProjectId && x.OrganizationId == organizationId, cancellationToken)) return NotFound();
        context.Apis.Add(new Api { OrganizationId = organizationId, ProjectId = input.ProjectId, Name = input.Name, Description = input.Description, BaseUrl = input.BaseUrl });
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ApiInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var api = await context.Apis.SingleOrDefaultAsync(x => x.Id == id && x.OrganizationId == organizationId, cancellationToken);
        if (api is null) return NotFound();
        if (!ModelState.IsValid) return View(api);
        api.Name = input.Name; api.Description = input.Description; api.BaseUrl = input.BaseUrl; api.ProjectId = input.ProjectId;
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var api = await context.Apis.SingleOrDefaultAsync(x => x.Id == id && x.OrganizationId == organizationId, cancellationToken);
        if (api is null) return NotFound();
        context.Apis.Remove(api); await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEndpoint(int id, EndpointInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        if (!ModelState.IsValid) return View("Details", input);
        if (!await context.Apis.AnyAsync(x => x.Id == id && x.OrganizationId == organizationId, cancellationToken)) return NotFound();
        context.Apiendpoints.Add(new Apiendpoint { ApiId = id, Path = input.Path, Method = input.Method });
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Details), new { id });
    }
}
