
using System.Threading.Tasks;
using Bussinessamnibus.WebApp.Data;
using Bussinessamnibus.WebApp.Modules.Metrc.Dtos;
using System.Collections.Generic;

namespace Bussinessamnibus.WebApp.Modules.Metrc
{
    public class MetrcIntegrationService
    {
        private readonly MetrcApiClient _apiClient;
        private readonly AppDbContext _dbContext;

        public MetrcIntegrationService(MetrcApiClient apiClient, AppDbContext dbContext)
        {
            _apiClient = apiClient;
            _dbContext = dbContext;
        }

        public async Task SyncInventoryAsync(string licenseNumber)
        {
            // 1. Fetch packages from Metrc
            var metrcPackages = await _apiClient.GetPackagesAsync(licenseNumber);

            // 2. Fetch local items
            // var localItems = await _dbContext.Items.ToListAsync();

            // 3. Compare and update (placeholder logic)
            await Task.CompletedTask;
        }

        public async Task ReportSalesAsync(string licenseNumber, System.DateTime date)
        {
            // 1. Gather unreported sales from local DB
            // var salesToReport = await _dbContext.Transactions.Where(...).ToListAsync();

            // 2. Map to Metrc DTOs
            var metrcSales = new List<MetrcSale>(); // Placeholder

            // 3. Post to Metrc
            await _apiClient.PostSalesReceiptsAsync(licenseNumber, metrcSales);

            // 4. Mark local sales as reported
            await Task.CompletedTask;
        }
    }
}
