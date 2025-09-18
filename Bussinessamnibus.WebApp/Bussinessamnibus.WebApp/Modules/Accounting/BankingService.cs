using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bussinessamnibus.WebApp.Modules.Accounting
{
    public interface IBankingService
    {
        Task<List<BankTransaction>> GetBankTransactionsAsync(int bankAccountId);
        Task<BankTransaction?> GetBankTransactionByIdAsync(int id);
        Task<BankTransaction> CreateBankTransactionAsync(BankTransaction bankTransaction);
        Task<BankReconciliation> CreateBankReconciliationAsync(BankReconciliation bankReconciliation);
        Task<BankReconciliation?> GetBankReconciliationByIdAsync(int id);
        Task<List<BankReconciliation>> GetBankReconciliationsAsync(int bankAccountId);
    }

    public class BankingService : IBankingService
    {
        private readonly AppDbContext _context;

        public BankingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BankTransaction> CreateBankTransactionAsync(BankTransaction bankTransaction)
        {
            _context.BankTransactions.Add(bankTransaction);
            await _context.SaveChangesAsync();
            return bankTransaction;
        }

        public async Task<BankTransaction?> GetBankTransactionByIdAsync(int id)
        {
            return await _context.BankTransactions.FindAsync(id);
        }

        public async Task<List<BankTransaction>> GetBankTransactionsAsync(int bankAccountId)
        {
            return await _context.BankTransactions.Where(t => t.BankAccountId == bankAccountId).ToListAsync();
        }

        public async Task<BankReconciliation> CreateBankReconciliationAsync(BankReconciliation bankReconciliation)
        {
            _context.BankReconciliations.Add(bankReconciliation);
            await _context.SaveChangesAsync();
            return bankReconciliation;
        }

        public async Task<BankReconciliation?> GetBankReconciliationByIdAsync(int id)
        {
            return await _context.BankReconciliations.Include(r => r.UnreconciledTransactions).FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<BankReconciliation>> GetBankReconciliationsAsync(int bankAccountId)
        {
            return await _context.BankReconciliations.Where(r => r.BankAccountId == bankAccountId).ToListAsync();
        }
    }
}