using API.Mappings;
using Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Service.Abstraction;
using Services.Implementations;
using Services.Mapping;
using Shared.DTOs.Settings;


namespace Services 
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddScoped<IUserService, UserService>();
            services.AddAutoMapper(cfg =>
            {
                // 1. Admin & Users
                cfg.AddProfile<AdminMappingProfile>();
                cfg.AddProfile<UserMappingProfile>();

                // 2. Auth
                cfg.AddProfile<AuthMappingProfile>();

                // 3. Campaigns & Donations
                cfg.AddProfile<CampaignMappingProfile>();
                cfg.AddProfile<DonationMappingProfile>();

                // 4. Beneficiary
                cfg.AddProfile<BeneficiaryMappingProfile>();

                // 5. CMS & Volunteering
                cfg.AddProfile<CMSMappingProfile>();
                cfg.AddProfile<VolunteeringMappingProfile>();

                // 6. Notifications & Gamification
                cfg.AddProfile<NotificationMappingProfile>();
                cfg.AddProfile<GamificationMappingProfile>();

               

                // 8. Beneficiary
                cfg.AddProfile<BeneficiaryMappingProfile>();
            });
            services.AddScoped<IDonationService, DonationService>();
            services.AddScoped<ICampaignService, CampaignService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IRealTimeService, RealTimeService>();
            services.AddScoped<IBackgroundJobService, BackgroundJobService>();
            
            // Register Jobs
            services.AddScoped<Services.Jobs.EmailJobs>();
            services.AddScoped<Services.Jobs.AIJobs>();
            services.AddScoped<Services.Jobs.ReportJobs>();
            services.AddScoped<Services.Jobs.GamificationJobs>();

            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IVolunteeringService, VolunteeringService>();
            services.AddScoped<IGamificationService, GamificationService>();
            services.Configure<FawaterakSettings>(configuration.GetSection("Fawaterak"));
            services.AddHttpClient<IPaymentService, FawaterakService>();
            services.AddScoped<IBeneficiaryService, BeneficiaryService>();
            services.AddScoped<ICMSService, CMSService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddHttpClient<IAIService, AIService>();
            services.AddScoped<ICacheService, RedisCacheService>();
            services.AddScoped<IPresenceService, PresenceService>();
            services.AddScoped<ICommunityService, CommunityService>();
            return services;
        }
    }
}