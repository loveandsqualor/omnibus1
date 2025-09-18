using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bussinessamnibus.WebApp.Modules.Accounting
{
    public interface IAccountsReceivableService
    {
        Task<List<Receivable>> GetReceivablesAsync();
        Task<Receivable?> GetReceivableByIdAsync(int id);
        Task<Receivable> CreateReceivableAsync(Receivable receivable);
        Task<Receivable> UpdateReceivableAsync(Receivable receivable);
        Task DeleteReceivableAsync(int id);
    }

    public class AccountsReceivableService : IAccountsReceivableService
    {
        private readonly AppDbContext _context;

        public AccountsReceivableService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Receivable> CreateReceivableAsync(Receivable receivable)
        {
            _context.Receivables.Add(receivable);
            await _context.SaveChangesAsync();
            return receivable;
        }

        public async Task DeleteReceivableAsync(int id)
        {
            var receivable = await _context.Receivables.FindAsync(id);
            if (receivable != null)
            {
                _context.Receivables.Remove(receivable);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Receivable?> GetReceivableByIdAsync(int id)
        {
            return await _context.Receivables.Include(r => r.Customer).FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Receivable>> GetReceivablesAsync()
        {
            return await _context.Receivables.Include(r => r.Customer).ToListAsync();
        }

        public async Task<Receivable> UpdateReceivableAsync(Receivable receivable)
        {
            _context.Entry(receivable).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return receivable;
        }
    }
}