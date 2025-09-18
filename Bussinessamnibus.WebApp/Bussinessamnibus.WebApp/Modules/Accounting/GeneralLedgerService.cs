using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bussinessamnibus.WebApp.Modules.Accounting
{
    public interface IGeneralLedgerService
    {
        Task<List<LedgerAccount>> GetLedgerAccountsAsync();
        Task<LedgerAccount?> GetLedgerAccountByIdAsync(int id);
        Task<LedgerAccount> CreateLedgerAccountAsync(LedgerAccount ledgerAccount);
        Task<LedgerAccount> UpdateLedgerAccountAsync(LedgerAccount ledgerAccount);
        Task DeleteLedgerAccountAsync(int id);
        Task<List<JournalEntry>> GetJournalEntriesAsync();
        Task<JournalEntry?> GetJournalEntryByIdAsync(int id);
        Task<JournalEntry> CreateJournalEntryAsync(JournalEntry journalEntry);
    }

    public class GeneralLedgerService : IGeneralLedgerService
    {
        private readonly AppDbContext _context;

        public GeneralLedgerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LedgerAccount> CreateLedgerAccountAsync(LedgerAccount ledgerAccount)
        {
            _context.LedgerAccounts.Add(ledgerAccount);
            await _context.SaveChangesAsync();
            return ledgerAccount;
        }

        public async Task DeleteLedgerAccountAsync(int id)
        {
            var ledgerAccount = await _context.LedgerAccounts.FindAsync(id);
            if (ledgerAccount != null)
            {
                _context.LedgerAccounts.Remove(ledgerAccount);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<LedgerAccount?> GetLedgerAccountByIdAsync(int id)
        {
            return await _context.LedgerAccounts.FindAsync(id);
        }

        public async Task<List<LedgerAccount>> GetLedgerAccountsAsync()
        {
            return await _context.LedgerAccounts.ToListAsync();
        }

        public async Task<LedgerAccount> UpdateLedgerAccountAsync(LedgerAccount ledgerAccount)
        {
            _context.Entry(ledgerAccount).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return ledgerAccount;
        }

        public async Task<JournalEntry> CreateJournalEntryAsync(JournalEntry journalEntry)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.JournalEntries.Add(journalEntry);
                await _context.SaveChangesAsync();

                foreach (var item in journalEntry.Items)
                {
                    var account = await _context.LedgerAccounts.FindAsync(item.LedgerAccountId);
                    if (account != null)
                    {
                        account.Balance += item.Debit;
                        account.Balance -= item.Credit;
                    }
                }
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return journalEntry;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<JournalEntry>> GetJournalEntriesAsync()
        {
            return await _context.JournalEntries.Include(j => j.Items).ThenInclude(i => i.LedgerAccount).ToListAsync();
        }

        public async Task<JournalEntry?> GetJournalEntryByIdAsync(int id)
        {
            return await _context.JournalEntries.Include(j => j.Items).ThenInclude(i => i.LedgerAccount).FirstOrDefaultAsync(j => j.Id == id);
        }
    }
}