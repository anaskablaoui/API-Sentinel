using APiSentinel.Data;
using APiSentinel.Models;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Controllers;

public sealed class OrganizationController(ApiMonitoringContext context) : OrganizationScopedController
{
    public async Task<IActionResult> Details(CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var organization = await context.Organizations.Include(x => x.Memberships).ThenInclude(x => x.User).SingleOrDefaultAsync(x => x.Id == organizationId, cancellationToken);
        return organization is null ? NotFound() : View(organization);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(OrganizationInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var organization = await context.Organizations.SingleOrDefaultAsync(x => x.Id == organizationId, cancellationToken);
        if (organization is null) return NotFound();
        if (!ModelState.IsValid) return View(organization);
        organization.Name = input.Name; organization.Slug = input.Slug; organization.Status = input.Status;
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Details));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMember(MembershipInputModel input, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        if (!ModelState.IsValid || !await context.Users.AnyAsync(x => x.Id == input.UserId, cancellationToken)) return BadRequest(ModelState);
        if (await context.Memberships.AnyAsync(x => x.UserId == input.UserId && x.OrganizationId == organizationId, cancellationToken)) return Conflict();
        context.Memberships.Add(new Membership { UserId = input.UserId, OrganizationId = organizationId, Role = input.Role });
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Details));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMember(int userId, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var membership = await context.Memberships.SingleOrDefaultAsync(x => x.UserId == userId && x.OrganizationId == organizationId, cancellationToken);
        if (membership is null) return NotFound();
        context.Memberships.Remove(membership); await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Details));
    }
}
