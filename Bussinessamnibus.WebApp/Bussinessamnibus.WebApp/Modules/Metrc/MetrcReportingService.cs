
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Bussinessamnibus.WebApp.Modules.Metrc
{
    public class MetrcReportingService : BackgroundService
    {
        private readonly ILogger<MetrcReportingService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public MetrcReportingService(ILogger<MetrcReportingService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Metrc Reporting Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var metrcService = scope.ServiceProvider.GetRequiredService<MetrcIntegrationService>();
                        _logger.LogInformation("Running daily Metrc sales report.");
                        // The license number would typically come from config
                        await metrcService.ReportSalesAsync("YOUR_FACILITY_LICENSE_NUMBER", DateTime.Today.AddDays(-1));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while reporting Metrc sales.");
                }

                // Wait 24 hours before running again
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }

            _logger.LogInformation("Metrc Reporting Service is stopping.");
        }
    }
}
