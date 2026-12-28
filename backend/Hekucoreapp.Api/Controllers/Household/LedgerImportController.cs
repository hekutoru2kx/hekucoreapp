using System.Text.Json;
using Hekucoreapp.Application.Interfaces;
using Hekucoreapp.Domain.Enums.Permissions;
using Hekucoreapp.Domain.Household.Interfaces;
using Hekucoreapp.Domain.Household.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hekucoreapp.Api.Controllers.Household;

// Creates accounts, lists and transactions at once, so it needs both permissions.
[Route("api/household/ledger/import")]
[Authorize(Policy = nameof(LedgerPermission) + "." + nameof(LedgerPermission.ManageSetup))]
[Authorize(Policy = nameof(LedgerPermission) + "." + nameof(LedgerPermission.Create))]
[RequestSizeLimit(10 * 1024 * 1024)]
public class LedgerImportController(ILedgerImportService service, ICategoryLogger categoryLogger) : HouseholdControllerBase(categoryLogger)
{
    // Changes nothing.
    [HttpPost("preview")]
    public Task<IActionResult> Preview(IFormFile file) => RunAsync(async () =>
    {
        await using var stream = file.OpenReadStream();
        return await service.PreviewAsync(stream);
    });

    // actors: LedgerImportActorChoice[] as JSON, because the request is a file upload form.
    [HttpPost]
    public async Task<IActionResult> Import(IFormFile file, [FromForm] string? actors)
    {
        List<LedgerImportActorChoice> choices;
        try
        {
            choices = JsonSerializer.Deserialize<List<LedgerImportActorChoice>>(actors ?? "[]", JsonSerializerOptions.Web) ?? [];
        }
        catch (JsonException)
        {
            return BadRequest();
        }
        // Importing must not be a way around the permission to register people.
        if (choices.Any(c => c.CreatePerson) && !User.HasClaim(nameof(PersonsPermission), nameof(PersonsPermission.Create))) return Forbid();

        return await RunAsync(async () =>
        {
            await using var stream = file.OpenReadStream();
            return await service.ImportAsync(stream, choices);
        });
    }
}
