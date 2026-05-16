using API.Extensions;
using Hangfire;
using Hangfire.SqlServer;
using Persistence;
using Serilog;
using Services;
using Shared.DTOs.Settings;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Hangfire", Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.File("Logs/System/Log-.txt", 
        rollingInterval: RollingInterval.Day, 
        retainedFileCountLimit: 14)
    .WriteTo.File(new Serilog.Formatting.Json.JsonFormatter(), "Logs/Structured/Log-.json", 
        rollingInterval: RollingInterval.Day, 
        retainedFileCountLimit: 30)
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("RedisConnection") ?? "localhost:6379";
    options.InstanceName = "CharityPlatform_";
});

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
}).AddJsonProtocol();

builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddBusinessServices(builder.Configuration);
builder.Services.AddApiServices(builder.Configuration);

// Hangfire Configuration
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

builder.Services.AddHangfireServer(options =>
{
    options.Queues = new[] { "critical", "default", "heavy" };
    options.WorkerCount = System.Environment.ProcessorCount * 2;
});

var app = builder.Build();

app.UseMiddleware<API.Middlewares.CorrelationIdMiddleware>();
app.UseMiddleware<API.Middlewares.RequestLoggingMiddleware>();
app.UseMiddleware<API.Middlewares.ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Charity Platform API v1");
    c.SwaggerEndpoint("/swagger/Admin/swagger.json", "Admin APIs");
    c.SwaggerEndpoint("/swagger/Admin Dashboard/swagger.json", "Admin Dashboard");
    c.SwaggerEndpoint("/swagger/Admin Users/swagger.json", "Admin Users");
    c.SwaggerEndpoint("/swagger/Admin Financials/swagger.json", "Admin Financials");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

app.UseCors(policy => policy
    .SetIsOriginAllowed(_ => true) // Allow any origin with credentials
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials());

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.UseHangfireDashboard("/jobs", new DashboardOptions
{
    DashboardTitle = "Charity Platform - Job Monitor",
    Authorization = new[] { new Presentation.Filters.HangfireDashboardAuthorizationFilter() }
});

app.MapHub<Services.Hubs.NotificationHub>("/hubs/notification");

// Setup Recurring Jobs
using (var scope = app.Services.CreateScope())
{
    var jobService = scope.ServiceProvider.GetRequiredService<Service.Abstraction.IBackgroundJobService>();
    
    // Weekly Transparency Report (Every Sunday at Midnight)
    jobService.AddOrUpdateRecurringJob<Services.Jobs.ReportJobs>(
        "weekly-transparency-report", 
        x => x.GenerateWeeklyTransparencyReportAsync(), 
        Cron.Weekly(DayOfWeek.Sunday));

    // Daily OTP Cleanup (Every Day at 1 AM)
    jobService.AddOrUpdateRecurringJob<Services.Jobs.ReportJobs>(
        "daily-otp-cleanup", 
        x => x.CleanupExpiredOtpCodesAsync(), 
        Cron.Daily(1));

    // Daily Challenges Reset (Every Day at Midnight)
    jobService.AddOrUpdateRecurringJob<Services.Jobs.GamificationJobs>(
        "daily-challenges-reset",
        x => x.ProcessDailyChallengesResetAsync(),
        Cron.Daily());

    // Monthly Top Contributor Rewards (1st of Every Month)
    jobService.AddOrUpdateRecurringJob<Services.Jobs.GamificationJobs>(
        "monthly-top-contributor-rewards",
        x => x.ProcessMonthlyTopContributorRewardsAsync(),
        Cron.Monthly(1));
    // Call the Seeder
    try
    {
        await Persistence.Seeding.DefaultRolesAndAdminSeeder.SeedAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();