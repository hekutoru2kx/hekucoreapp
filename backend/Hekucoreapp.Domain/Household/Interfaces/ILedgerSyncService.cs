using Hekucoreapp.Domain.Enums.Permissions;
using Hekucoreapp.Domain.Household.Models;

namespace Hekucoreapp.Domain.Household.Interfaces;

public interface ILedgerSyncService
{
    Task<LedgerSyncChangesResult> GetChangesAsync(long after, int limit, string userId);

    // Each change is saved on its own: one that fails doesn't stop the others.
    Task<IReadOnlyList<LedgerSyncChangeResult>> ApplyAsync(IReadOnlyList<LedgerSyncChange> changes, Func<LedgerPermission, bool> isAllowed);
}
