using APiSentinel.Data;
using APiSentinel.Models;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Controllers;

public sealed class MonitoringController(ApiMonitoringContext context) : OrganizationScopedController
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        return View(await context.MonitoringConfigurations.Where(x => x.ApiRequest.Endpoint!.Api.OrganizationId == organizationId).Include(x => x.ApiRequest).ThenInclude(x => x.Endpoint).Include(x => x.MonitoringReports).ToListAsync(cancellationToken));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MonitoringConfigurationInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        if (!ModelState.IsValid) return View(input);
        if (!await context.ApiRequests.AnyAsync(x => x.Id == input.ApiRequestId && x.Endpoint!.Api.OrganizationId == organizationId, cancellationToken)) return NotFound();
        context.MonitoringConfigurations.Add(new MonitoringConfiguration { ApiRequestId = input.ApiRequestId, Frequency = input.Frequency, Enabled = input.Enabled, ExpectedStatus = input.ExpectedStatus });
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MonitoringConfigurationInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var configuration = await context.MonitoringConfigurations.Where(x => x.Id == id && x.ApiRequest.Endpoint!.Api.OrganizationId == organizationId).SingleOrDefaultAsync(cancellationToken);
        if (configuration is null) return NotFound();
        if (!ModelState.IsValid) return View(configuration);
        configuration.Frequency = input.Frequency; configuration.Enabled = input.Enabled; configuration.ExpectedStatus = input.ExpectedStatus;
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var configuration = await context.MonitoringConfigurations.Where(x => x.Id == id && x.ApiRequest.Endpoint!.Api.OrganizationId == organizationId).SingleOrDefaultAsync(cancellationToken);
        if (configuration is null) return NotFound();
        context.MonitoringConfigurations.Remove(configuration); await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Reports(int id, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var reports = context.MonitoringReports.Where(x => x.MonitoringConfigurationId == id && x.MonitoringConfiguration.ApiRequest.Endpoint!.Api.OrganizationId == organizationId);
        return View(await reports.OrderByDescending(x => x.Period).ToListAsync(cancellationToken));
    }
}
