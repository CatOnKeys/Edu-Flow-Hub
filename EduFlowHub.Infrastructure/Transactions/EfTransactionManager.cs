using EduFlowHub.Application.Services;
using Microsoft.EntityFrameworkCore.Storage;
using EduFlowHub.Infrastructure.Data;

namespace EduFlowHub.Infrastructure.Transactions
{
    public class EfTransactionManager : ITransactionManager
    {
        private readonly AppDbContext _context;

        public EfTransactionManager(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IApplicationTransaction> BeginTransactionAsync()
        {
            var transaction = await _context.Database.BeginTransactionAsync();
            return new EfApplicationTransaction(transaction);
        }
    }

    internal class EfApplicationTransaction : IApplicationTransaction
    {
        private readonly IDbContextTransaction _transaction;

        public EfApplicationTransaction(IDbContextTransaction transaction)
        {
            _transaction = transaction;
        }

        public Task CommitAsync()
        {
            return _transaction.CommitAsync();
        }

        public ValueTask DisposeAsync()
        {
            return _transaction.DisposeAsync();
        }
    }
}