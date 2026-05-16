using Service.Abstraction;
using System;
using System.Threading.Tasks;
using Hangfire;
using Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Services.Jobs
{
    public class ReportJobs
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReportJobs> _logger;

        public ReportJobs(IUnitOfWork unitOfWork, ILogger<ReportJobs> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [Queue("default")]
        public async Task GenerateWeeklyTransparencyReportAsync()
        {
            _logger.LogInformation("Starting weekly transparency report generation at {Time}", DateTime.UtcNow);
            
            // Logic to aggregate donations and expenses
            // This is where enterprise analytics would happen
            await Task.Delay(2000); 

            _logger.LogInformation("Finished weekly transparency report generation.");
        }

        [Queue("default")]
        public async Task CleanupExpiredOtpCodesAsync()
        {
            _logger.LogInformation("Starting background cleanup of expired OTP codes...");
            // Logic to delete or nullify expired OTPs from ApplicationUser table
            await Task.Delay(1000);
            _logger.LogInformation("Finished cleanup.");
        }
    }
}
