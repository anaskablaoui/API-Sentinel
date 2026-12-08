using APiSentinel.Data;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Controllers;

public sealed class DashboardController(ApiMonitoringContext context) : OrganizationScopedController
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();

        var executions = context.ExecutionResults.Where(x => x.ApiRequest.Endpoint!.Api.OrganizationId == organizationId);
        var model = new DashboardViewModel
        {
            ProjectCount = await context.Projects.CountAsync(x => x.OrganizationId == organizationId, cancellationToken),
            ApiCount = await context.Apis.CountAsync(x => x.OrganizationId == organizationId, cancellationToken),
            ExecutionCount = await executions.CountAsync(cancellationToken),
            SuccessfulExecutionCount = await executions.CountAsync(x => x.Success, cancellationToken),
            FailedExecutionCount = await executions.CountAsync(x => !x.Success, cancellationToken),
            RecentExecutions = await executions.Include(x => x.ApiRequest).ThenInclude(x => x.Endpoint).OrderByDescending(x => x.ExecutionDate).Take(20).ToListAsync(cancellationToken),
            MonitoringConfigurations = await context.MonitoringConfigurations.Include(x => x.ApiRequest).ThenInclude(x => x.Endpoint).Where(x => x.ApiRequest.Endpoint!.Api.OrganizationId == organizationId).ToListAsync(cancellationToken)
        };
        return View(model);
    }
}
