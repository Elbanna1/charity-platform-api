using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Context
{
    public class ApplicationDbContext: IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<CampaignImage> CampaignImages { get; set; }
        public DbSet<CampaignUpdate> CampaignUpdates { get; set; }
        public DbSet<CampaignComment> CampaignComments { get; set; }
        public DbSet<CampaignInteraction> CampaignInteractions { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<VolunteeringOpportunity> VolunteeringOpportunities { get; set; }
        public DbSet<VolunteeringImage> VolunteeringImages { get; set; }
        public DbSet<VolunteeringApplication> VolunteeringApplications { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<UserBadge> UserBadges { get; set; }
        public DbSet<SupportRequest> SupportRequests { get; set; }
        public DbSet<SupportRequestDocument> SupportRequestDocuments { get; set; }
        public DbSet<AppreciationMessage> AppreciationMessages { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<Challenge> Challenges { get; set; }
        public DbSet<VolunteerChallenge> VolunteerChallenges { get; set; }
     
        public DbSet<TransparencyReport> TransparencyReports { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<CommunityPost> CommunityPosts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Reaction> Reactions { get; set; }

        // CMS & Admin Management
        public DbSet<CMSPage> CMSPages { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<ThemeSetting> ThemeSettings { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyRefrences).Assembly);
        }
    }
}
