
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Bussinessamnibus.WebApp.Modules.Metrc.Dtos;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace Bussinessamnibus.WebApp.Modules.Metrc
{
    public class MetrcApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public MetrcApiClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            var vendorApiKey = _configuration["Metrc:VendorApiKey"];
            var userApiKey = _configuration["Metrc:UserApiKey"];
            var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{vendorApiKey}:{userApiKey}"));
            
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {auth}");
        }

        // Placeholder methods for Metrc API endpoints

        public async Task<IEnumerable<MetrcPackage>> GetPackagesAsync(string licenseNumber)
        {
            // Example: return await _httpClient.GetFromJsonAsync<IEnumerable<MetrcPackage>>($"packages/v1/active?licenseNumber={licenseNumber}");
            return new List<MetrcPackage>(); // Placeholder
        }

        public async Task<IEnumerable<MetrcSale>> GetSalesReceiptsAsync(string licenseNumber)
        {
            // Example: return await _httpClient.GetFromJsonAsync<IEnumerable<MetrcSale>>($"sales/v1/receipts?licenseNumber={licenseNumber}");
            return new List<MetrcSale>(); // Placeholder
        }

        public async Task PostSalesReceiptsAsync(string licenseNumber, List<MetrcSale> sales)
        {
            // Example: await _httpClient.PostAsJsonAsync($"sales/v1/receipts?licenseNumber={licenseNumber}", sales);
            await Task.CompletedTask; // Placeholder
        }
    }
}
