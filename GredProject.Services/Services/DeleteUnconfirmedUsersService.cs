using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace LungCare.Business.Services
{
    public class DeleteUnconfirmedUsersService : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<DeleteUnconfirmedUsersService> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

        public DeleteUnconfirmedUsersService(IConfiguration configuration, ILogger<DeleteUnconfirmedUsersService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🕐 DeleteUnconfirmedUsersService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                    using (var command = new SqlCommand("DeleteUnconfirmedUsersAfter24Hours", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@MinutesLimit", 3);

                        await connection.OpenAsync(stoppingToken);

                        int deleted = await command.ExecuteNonQueryAsync(stoppingToken); // ← هنا التنفيذ الفعلي
                        _logger.LogInformation($"✅ Deleted {deleted} unconfirmed users older than 3 minutes.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error while deleting unconfirmed users.");
                }

                await Task.Delay(_checkInterval, stoppingToken);
            }
        }
    }
}
