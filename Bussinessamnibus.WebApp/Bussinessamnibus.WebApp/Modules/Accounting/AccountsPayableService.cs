using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bussinessamnibus.WebApp.Modules.Accounting
{
    public interface IAccountsPayableService
    {
        Task<List<Payable>> GetPayablesAsync();
        Task<Payable?> GetPayableByIdAsync(int id);
        Task<Payable> CreatePayableAsync(Payable payable);
        Task<Payable> UpdatePayableAsync(Payable payable);
        Task DeletePayableAsync(int id);
    }

    public class AccountsPayableService : IAccountsPayableService
    {
        private readonly AppDbContext _context;

        public AccountsPayableService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Payable> CreatePayableAsync(Payable payable)
        {
            _context.Payables.Add(payable);
            await _context.SaveChangesAsync();
            return payable;
        }

        public async Task DeletePayableAsync(int id)
        {
            var payable = await _context.Payables.FindAsync(id);
            if (payable != null)
            {
                _context.Payables.Remove(payable);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Payable?> GetPayableByIdAsync(int id)
        {
            return await _context.Payables.Include(p => p.Supplier).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Payable>> GetPayablesAsync()
        {
            return await _context.Payables.Include(p => p.Supplier).ToListAsync();
        }

        public async Task<Payable> UpdatePayableAsync(Payable payable)
        {
            _context.Entry(payable).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return payable;
        }
    }
}