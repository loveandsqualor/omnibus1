using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bussinessamnibus.WebApp.Modules.Accounting
{
    public interface IBudgetingService
    {
        Task<List<Budget>> GetBudgetsAsync();
        Task<Budget?> GetBudgetByIdAsync(int id);
        Task<Budget> CreateBudgetAsync(Budget budget);
        Task<Budget> UpdateBudgetAsync(Budget budget);
        Task DeleteBudgetAsync(int id);
    }

    public class BudgetingService : IBudgetingService
    {
        private readonly AppDbContext _context;

        public BudgetingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Budget> CreateBudgetAsync(Budget budget)
        {
            _context.Budgets.Add(budget);
            await _context.SaveChangesAsync();
            return budget;
        }

        public async Task DeleteBudgetAsync(int id)
        {
            var budget = await _context.Budgets.FindAsync(id);
            if (budget != null)
            {
                _context.Budgets.Remove(budget);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Budget?> GetBudgetByIdAsync(int id)
        {
            return await _context.Budgets.Include(b => b.LedgerAccount).FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Budget>> GetBudgetsAsync()
        {
            return await _context.Budgets.Include(b => b.LedgerAccount).ToListAsync();
        }

        public async Task<Budget> UpdateBudgetAsync(Budget budget)
        {
            _context.Entry(budget).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return budget;
        }
    }
}