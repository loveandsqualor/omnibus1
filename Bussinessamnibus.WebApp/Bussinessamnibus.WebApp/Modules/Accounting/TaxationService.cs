using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Bussinessamnibus.WebApp.Modules.Accounting
{
    public interface ITaxationService
    {
        Task<List<Tax>> GetTaxesAsync();
        Task<Tax?> GetTaxByIdAsync(int id);
        Task<Tax> CreateTaxAsync(Tax tax);
        Task<Tax> UpdateTaxAsync(Tax tax);
        Task DeleteTaxAsync(int id);
    }

    public class TaxationService : ITaxationService
    {
        private readonly AppDbContext _context;

        public TaxationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Tax> CreateTaxAsync(Tax tax)
        {
            _context.Taxes.Add(tax);
            await _context.SaveChangesAsync();
            return tax;
        }

        public async Task DeleteTaxAsync(int id)
        {
            var tax = await _context.Taxes.FindAsync(id);
            if (tax != null)
            {
                _context.Taxes.Remove(tax);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Tax?> GetTaxByIdAsync(int id)
        {
            return await _context.Taxes.FindAsync(id);
        }

        public async Task<List<Tax>> GetTaxesAsync()
        {
            return await _context.Taxes.ToListAsync();
        }

        public async Task<Tax> UpdateTaxAsync(Tax tax)
        {
            _context.Entry(tax).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return tax;
        }
    }
}