using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace APiSentinel.Controllers;

[Authorize]
public abstract class OrganizationScopedController : Controller
{
    protected bool TryGetOrganizationId(out int organizationId)
    {
        var value = User.FindFirstValue("OrganizationId")
            ?? User.FindFirstValue("organization_id")
            ?? User.FindFirstValue("org_id");
        return int.TryParse(value, out organizationId) && organizationId > 0;
    }

    protected IActionResult TenantConfigurationMissing() => StatusCode(StatusCodes.Status501NotImplemented, "Authentication with an organization_id claim is required for tenant-scoped operations.");
}
