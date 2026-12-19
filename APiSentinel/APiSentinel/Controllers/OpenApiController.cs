using APiSentinel.Data;
using APiSentinel.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Controllers;

public sealed class OpenApiController(ApiMonitoringContext context, IOpenApiImportService? importService = null) : OrganizationScopedController
{
    public IActionResult Index() => TryGetOrganizationId(out _) ? View("~/Views/OpenApi/import.cshtml") : TenantConfigurationMissing();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(int apiId, IFormFile? specification, string? url, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        if (importService is null) return StatusCode(StatusCodes.Status501NotImplemented, "Register IOpenApiImportService to import OpenAPI specifications.");
        if (!await context.Apis.AnyAsync(x => x.Id == apiId && x.OrganizationId == organizationId, cancellationToken)) return NotFound();
        IReadOnlyCollection<EndpointInput> endpoints;
        if (specification is not null && specification.Length > 0)
        {
            await using var stream = specification.OpenReadStream();
            endpoints = await importService.ImportAsync(stream, cancellationToken);
        }
        else if (Uri.TryCreate(url, UriKind.Absolute, out var specificationUrl)) endpoints = await importService.ImportFromUrlAsync(specificationUrl, cancellationToken);
        else { ModelState.AddModelError(string.Empty, "Provide an OpenAPI file or absolute URL."); return View("~/Views/OpenApi/import.cshtml"); }
        foreach (var endpoint in endpoints) context.Apiendpoints.Add(new Models.Apiendpoint { ApiId = apiId, Path = endpoint.Path, Method = endpoint.Method });
        await context.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Endpoints), new { apiId });
    }

    public async Task<IActionResult> Endpoints(int apiId, CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId)) return TenantConfigurationMissing();
        var api = await context.Apis.Where(x => x.Id == apiId && x.OrganizationId == organizationId).Include(x => x.Apiendpoints).SingleOrDefaultAsync(cancellationToken);
        return api is null ? NotFound() : View(api.Apiendpoints);
    }
}
