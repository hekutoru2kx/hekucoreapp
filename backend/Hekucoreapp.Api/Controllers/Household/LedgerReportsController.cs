using Hekucoreapp.Application.Interfaces;
using Hekucoreapp.Domain.Enums.Permissions;
using Hekucoreapp.Domain.Household.Interfaces;
using Hekucoreapp.Domain.Household.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hekucoreapp.Api.Controllers.Household;

[Route("api/household/ledger/reports")]
[Authorize(Policy = nameof(LedgerPermission) + "." + nameof(LedgerPermission.Read))]
public class LedgerReportsController(ILedgerReportService service, ICategoryLogger categoryLogger)
    : HouseholdControllerBase(categoryLogger)
{
    [HttpGet("summary")]
    public Task<IActionResult> GetSummary([FromQuery] LedgerReportQuery query) => RunAsync(() => service.GetSummaryAsync(query));

    [HttpGet("debts")]
    public Task<IActionResult> GetDebts() => RunAsync(service.GetDebtsAsync);
}
