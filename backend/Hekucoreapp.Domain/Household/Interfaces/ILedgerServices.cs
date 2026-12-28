using Hekucoreapp.Domain.Household.Enums;
using Hekucoreapp.Domain.Household.Models;
using Hekucoreapp.Domain.Models;

namespace Hekucoreapp.Domain.Household.Interfaces;

public interface ILedgerAccountService
{
    Task<IReadOnlyList<LedgerAccountResult>> GetAllAsync();
    Task<LedgerAccountResult> CreateAsync(SaveLedgerAccountRequest request);
    Task<LedgerAccountResult> UpdateAsync(Guid id, SaveLedgerAccountRequest request);
    Task DeleteAsync(Guid id, int version);
}

public interface ILedgerCatalogService
{
    Task<IReadOnlyList<LedgerCatalogItemResult>> GetAllAsync(LedgerCatalog catalog);
    Task<LedgerCatalogItemResult> CreateAsync(LedgerCatalog catalog, SaveLedgerCatalogItemRequest request);
    Task<LedgerCatalogItemResult> UpdateAsync(LedgerCatalog catalog, Guid id, SaveLedgerCatalogItemRequest request);
    Task DeleteAsync(LedgerCatalog catalog, Guid id, int version);
}

public interface ILedgerPeriodService
{
    Task<IReadOnlyList<LedgerPeriodResult>> GetAllAsync();
    Task SetStatusAsync(int code, LedgerPeriodStatus status);
}

public interface ILedgerTransactionService
{
    Task<LedgerOptionsResult> GetOptionsAsync(string userId);
    Task<PagedResult<LedgerTransactionResult>> GetPageAsync(LedgerTransactionQuery query);
    Task<LedgerTransactionResult?> GetByIdAsync(Guid id);
    Task<LedgerTransactionResult> CreateAsync(SaveLedgerTransactionRequest request);
    Task<LedgerTransactionResult> UpdateAsync(Guid id, SaveLedgerTransactionRequest request);
    Task DeleteAsync(Guid id, int version);
}
