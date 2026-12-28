using Hekucoreapp.Domain.Household.Models;

namespace Hekucoreapp.Domain.Household.Interfaces;

public interface ILedgerImportService
{
    Task<LedgerImportResult> PreviewAsync(Stream file);
    Task<LedgerImportResult> ImportAsync(Stream file, IReadOnlyList<LedgerImportActorChoice> actors);
}
