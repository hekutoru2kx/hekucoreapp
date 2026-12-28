using Hekucoreapp.Application.Interfaces;
using Hekucoreapp.Infrastructure.Email;

namespace Hekucoreapp.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly HekucoreappDbContext _context;
    private readonly EmailOutboxSignal _emailSignal;

    public UnitOfWork(HekucoreappDbContext context, EmailOutboxSignal emailSignal)
    {
        _context = context;
        _emailSignal = emailSignal;
    }

    public async Task<T> InTransactionAsync<T>(Func<Task<T>> work)
    {
        if (_context.Database.CurrentTransaction != null) return await work();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        var result = await work();
        await transaction.CommitAsync();

        // Emails queued inside the transaction only become visible to the sender now.
        _emailSignal.Notify();
        return result;
    }
}
