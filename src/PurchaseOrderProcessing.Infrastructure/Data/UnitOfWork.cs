using Microsoft.EntityFrameworkCore.Storage;
using PurchaseOrderProcessing.Application.Interfaces;

namespace PurchaseOrderProcessing.Infrastructure.Data;

/// <summary>
/// Implementa el patrón Unit of Work.
///
/// Permite tratar varias operaciones de base de datos como
/// una única unidad transaccional.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Inicia explícitamente una transacción en SQL Server.
    /// </summary>
    public async Task<ITransaction> BeginTransactionAsync()
    {
        var transaction =
            await _context.Database.BeginTransactionAsync();

        return new EfTransaction(transaction);
    }

    /// <summary>
    /// Persiste en la base de datos todos los cambios
    /// pendientes de Entity Framework.
    /// </summary>
    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    /// <summary>
    /// Adaptador interno que expone las operaciones necesarias
    /// para manejar una transacción sin acoplar Application
    /// directamente a Entity Framework.
    /// </summary>
    private sealed class EfTransaction : ITransaction
    {
        private readonly IDbContextTransaction _transaction;

        public EfTransaction(IDbContextTransaction transaction)
        {
            _transaction = transaction;
        }

        // Confirma definitivamente todos los cambios.
        public async Task CommitAsync()
        {
            await _transaction.CommitAsync();
        }

        // Revierte todos los cambios hechos dentro de la transacción.
        public async Task RollbackAsync()
        {
            await _transaction.RollbackAsync();
        }

        // Libera correctamente los recursos de la transacción.
        public ValueTask DisposeAsync()
        {
            return _transaction.DisposeAsync();
        }
    }
}