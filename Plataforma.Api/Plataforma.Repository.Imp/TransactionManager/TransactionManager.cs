using Microsoft.EntityFrameworkCore;
using Plataforma.Repository.Imp.Context;
using System.Data;
using ITransactionManagerInterface = Plataforma.Repository.ITransactionManager.ITransactionManager;

namespace Plataforma.Repository.Imp.TransactionManager;

/// <summary>
/// Gerenciador de transações do Entity Framework
/// </summary>
public class TransactionManager(PlataformaDbContext context) : ITransactionManagerInterface
{
    private readonly PlataformaDbContext _context = context;

    public async Task BeginTransactionAsync(IsolationLevel isolationLevel)
    {
        var activeTransaction = _context.Database.CurrentTransaction;
        if (activeTransaction == null)
        {
            var connection = _context.Database.GetDbConnection();
            if (connection.State == ConnectionState.Closed)
                await connection.OpenAsync();

            var tx = await connection.BeginTransactionAsync(isolationLevel);
            await _context.Database.UseTransactionAsync(tx);
        }
    }

    public async Task CommitTransactionsAsync()
    {
        var contextHasChanges = _context.ChangeTracker.HasChanges();

        if (contextHasChanges)
            await _context.SaveChangesAsync();

        var activeTransaction = _context.Database.CurrentTransaction;
        if (activeTransaction != null)
        {
            await activeTransaction.CommitAsync();
            await activeTransaction.DisposeAsync();
        }
    }

    public async Task RollbackTransactionsAsync()
    {
        var activeTransaction = _context.Database.CurrentTransaction;
        if (activeTransaction != null)
        {
            await activeTransaction.RollbackAsync();
            await activeTransaction.DisposeAsync();
        }
    }
}

