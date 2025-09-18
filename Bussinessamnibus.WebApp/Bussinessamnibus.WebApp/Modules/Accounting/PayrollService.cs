using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bussinessamnibus.WebApp.Modules.Accounting
{
    public interface IPayrollService
    {
        Task<List<Payroll>> GetPayrollsAsync();
        Task<Payroll?> GetPayrollByIdAsync(int id);
        Task<Payroll> CreatePayrollAsync(Payroll payroll);
        Task<Payroll> UpdatePayrollAsync(Payroll payroll);
        Task DeletePayrollAsync(int id);
        Task<List<Expense>> GetExpensesAsync();
        Task<Expense?> GetExpenseByIdAsync(int id);
        Task<Expense> CreateExpenseAsync(Expense expense);
        Task<Expense> UpdateExpenseAsync(Expense expense);
        Task DeleteExpenseAsync(int id);
    }

    public class PayrollService : IPayrollService
    {
        private readonly AppDbContext _context;

        public PayrollService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Payroll> CreatePayrollAsync(Payroll payroll)
        {
            _context.Payrolls.Add(payroll);
            await _context.SaveChangesAsync();
            return payroll;
        }

        public async Task DeletePayrollAsync(int id)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll != null)
            {
                _context.Payrolls.Remove(payroll);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Payroll?> GetPayrollByIdAsync(int id)
        {
            return await _context.Payrolls.Include(p => p.Employee).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Payroll>> GetPayrollsAsync()
        {
            return await _context.Payrolls.Include(p => p.Employee).ToListAsync();
        }

        public async Task<Payroll> UpdatePayrollAsync(Payroll payroll)
        {
            _context.Entry(payroll).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return payroll;
        }

        public async Task<Expense> CreateExpenseAsync(Expense expense)
        {
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task DeleteExpenseAsync(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Expense?> GetExpenseByIdAsync(int id)
        {
            return await _context.Expenses.Include(e => e.Employee).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<Expense>> GetExpensesAsync()
        {
            return await _context.Expenses.Include(e => e.Employee).ToListAsync();
        }

        public async Task<Expense> UpdateExpenseAsync(Expense expense)
        {
            _context.Entry(expense).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return expense;
        }
    }
}