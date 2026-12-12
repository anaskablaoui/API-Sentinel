using APiSentinel.Data;
using APiSentinel.Models;
using APiSentinel.Services;
using APiSentinel.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APiSentinel.Controllers;

public sealed class TestingController(
    ApiMonitoringContext context,
    IApiExecutionService? executionService = null
) : OrganizationScopedController
{
    // 1. Display all API requests
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId))
            return TenantConfigurationMissing();

        var requests = await context.ApiRequests
            .Where(x => x.Endpoint!.Api.OrganizationId == organizationId)
            .Include(x => x.Endpoint)
            .Include(x => x.Environment)
            .ToListAsync(cancellationToken);

        return View(requests);
    }

    // 2. Display one request and its execution history
    public async Task<IActionResult> Details(
        int? id,
        CancellationToken cancellationToken)
    {
        if (id is null)
            return NotFound();

        if (!TryGetOrganizationId(out var organizationId))
            return TenantConfigurationMissing();

        var apiRequest = await context.ApiRequests
            .Where(x => x.Id == id &&
                        x.Endpoint!.Api.OrganizationId == organizationId)
            .Include(x => x.Endpoint)
            .Include(x => x.Environment)
            .Include(x => x.ExecutionResults)
            .SingleOrDefaultAsync(cancellationToken);

        if (apiRequest is null)
            return NotFound();

        return View(apiRequest);
    }

    // 3. Display the creation form
    [HttpGet]
    public IActionResult Create()
    {
        if (!TryGetOrganizationId(out _))
            return TenantConfigurationMissing();

        return View();
    }

    // 4. Save a new API request
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ApiRequestInputModel input,
        CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId))
            return TenantConfigurationMissing();

        if (!ModelState.IsValid)
            return View(input);

        if (input.EndpointId is not null &&
            !await context.Apiendpoints.AnyAsync(
                x => x.Id == input.EndpointId &&
                     x.Api.OrganizationId == organizationId,
                cancellationToken))
        {
            return NotFound();
        }

        if (input.EnvironmentId is not null &&
            !await context.Environments.AnyAsync(
                x => x.Id == input.EnvironmentId &&
                     x.Project.OrganizationId == organizationId,
                cancellationToken))
        {
            return NotFound();
        }

        var apiRequest = new ApiRequest
        {
            EndpointId = input.EndpointId,
            EnvironmentId = input.EnvironmentId,
            Url = input.Url,
            Headers = input.Headers,
            Body = input.Body,
            Parameters = input.Parameters
        };

        context.ApiRequests.Add(apiRequest);

        await context.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    // 5. Execute an API request
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Execute(
        int id,
        CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId))
            return TenantConfigurationMissing();

        var apiRequest = await context.ApiRequests
            .Where(x => x.Id == id &&
                        x.Endpoint!.Api.OrganizationId == organizationId)
            .SingleOrDefaultAsync(cancellationToken);

        if (apiRequest is null)
            return NotFound();

        if (executionService is null)
        {
            return StatusCode(
                StatusCodes.Status501NotImplemented,
                "Register IApiExecutionService to execute HTTP requests."
            );
        }

        await executionService.ExecuteAsync(
            apiRequest,
            cancellationToken
        );

        return RedirectToAction(nameof(Details), new { id });
    }

    // 6. Display execution history
    public async Task<IActionResult> History(
        int? requestId,
        CancellationToken cancellationToken)
    {
        if (!TryGetOrganizationId(out var organizationId))
            return TenantConfigurationMissing();

        var results = context.ExecutionResults
            .Where(x =>
                x.ApiRequest.Endpoint!.Api.OrganizationId == organizationId);

        if (requestId is not null)
        {
            results = results.Where(
                x => x.ApiRequestId == requestId
            );
        }

        var history = await results
            .Include(x => x.ApiRequest)
            .ThenInclude(x => x.Endpoint)
            .OrderByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        return View(history);
    }

    public IActionResult Results() => View();
}