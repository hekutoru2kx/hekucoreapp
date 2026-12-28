using Hekucoreapp.Domain.Household.Models;

namespace Hekucoreapp.Domain.Household.Interfaces;

public interface ILedgerReportService
{
    Task<LedgerReportResult> GetSummaryAsync(LedgerReportQuery query);
    Task<IReadOnlyList<LedgerDebtResult>> GetDebtsAsync();
}
