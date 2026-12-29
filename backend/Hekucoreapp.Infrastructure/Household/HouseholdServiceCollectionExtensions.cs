using Hekucoreapp.Domain.Household.Interfaces;
using Hekucoreapp.Infrastructure.Household.Import;
using Microsoft.Extensions.DependencyInjection;

namespace Hekucoreapp.Infrastructure.Household;

public static class HouseholdServiceCollectionExtensions
{
    public static IServiceCollection AddHousehold(this IServiceCollection services) => services
        .AddScoped<ILedgerAccountService, LedgerAccountService>()
        .AddScoped<ILedgerCatalogService, LedgerCatalogService>()
        .AddScoped<ILedgerPeriodService, LedgerPeriodService>()
        .AddScoped<ILedgerTransactionService, LedgerTransactionService>()
        .AddScoped<ILedgerSyncService, LedgerSyncService>()
        .AddScoped<ILedgerReportService, LedgerReportService>()
        .AddScoped<ILedgerImportService, LedgerImportService>();
}
