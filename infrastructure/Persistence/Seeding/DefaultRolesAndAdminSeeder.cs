using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Persistence.Context;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Persistence.Seeding
{
    public static class DefaultRolesAndAdminSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DefaultRolesAndAdminSeeder");

            string[] roles = { "Admin", "User", "Beneficiary", "Organization" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                    logger.LogInformation("Seeded role: {Role}", role);
                }
            }

            var adminEmail = "admin@charity.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true,
                    Role = UserRole.Admin,
                    Status = "Active"
                };

                var result = await userManager.CreateAsync(newAdmin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                    logger.LogInformation("Seeded default admin account: {Email}", adminEmail);
                }
                else
                {
                    logger.LogError("Failed to seed default admin account: {Errors}", string.Join(", ", result.Errors));
                }
            }
            else
            {
                // Self-heal: make sure the existing admin row has the correct enum role.
                // (The UserRole enum numbering changed when Donor/Volunteer were merged into User.)
                if (adminUser.Role != UserRole.Admin)
                {
                    adminUser.Role = UserRole.Admin;
                    await userManager.UpdateAsync(adminUser);
                    logger.LogInformation("Corrected enum Role to Admin for existing admin user.");
                }

                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    logger.LogInformation("Assigned Admin role to existing admin user.");
                }
            }

            // Sync all existing users' Identity roles with their Enum role
            var allUsers = userManager.Users.ToList();
            foreach(var u in allUsers)
            {
                // Legacy rows may still hold role ints from the old 4-value enum
                // (Admin=1, Donor=2, Volunteer=3, Beneficiary=4). Remap anything that
                // is no longer a valid UserRole so the sync below never throws.
                if (!Enum.IsDefined(typeof(UserRole), u.Role))
                {
                    var legacy = (int)u.Role;
                    u.Role = legacy switch
                    {
                        1 => UserRole.Admin,
                        2 => UserRole.User,        // legacy Donor
                        3 => UserRole.User,        // legacy Volunteer
                        4 => UserRole.Beneficiary, // legacy Beneficiary
                        _ => UserRole.User
                    };
                    await userManager.UpdateAsync(u);
                    logger.LogInformation("Remapped legacy role {Legacy} -> {Role} for user {Email}", legacy, u.Role, u.Email);
                }

                var roleString = u.Role.ToString();
                if (!await userManager.IsInRoleAsync(u, roleString))
                {
                    // Optionally remove old roles if they only have one role allowed:
                    var currentRoles = await userManager.GetRolesAsync(u);
                    if (currentRoles.Count > 0)
                    {
                        await userManager.RemoveFromRolesAsync(u, currentRoles);
                    }
                    
                    await userManager.AddToRoleAsync(u, roleString);
                    logger.LogInformation("Synchronized Identity Role {Role} for user {Email}", roleString, u.Email);
                }
            }

            // Seed the donation milestone badges. RequiredXP here doubles as the
            // required total-donations amount in EGP — see GamificationService.GetMyBadgesAsync.
            var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var defaultBadges = new (string Name, string Desc, string Icon, int Required)[]
            {
                ("المبادر الأول",   "أول 1000 جنيه تبرع",         "workspace_premium", 1000),
                ("قلب العطاء",      "تجاوز 2000 جنيه تبرع",       "favorite",          2000),
                ("سفير المجتمع",    "تجاوز 4000 جنيه تبرع",       "diversity_1",       4000),
                ("راعي الخير",      "تجاوز 8000 جنيه تبرع",       "volunteer_activism",8000),
                ("صانع الأمل",      "تجاوز 16000 جنيه تبرع",      "auto_awesome",      16000),
            };

            foreach (var (name, desc, icon, required) in defaultBadges)
            {
                var existing = await db.Badges.FirstOrDefaultAsync(b => b.Name == name);
                if (existing == null)
                {
                    db.Badges.Add(new Badge
                    {
                        Name = name,
                        Description = desc,
                        IconUrl = icon,
                        RequiredXP = required
                    });
                    logger.LogInformation("Seeded badge: {Badge}", name);
                }
                else
                {
                    // Keep description/icon/threshold in sync if the seeder values ever change.
                    bool changed = false;
                    if (existing.Description != desc) { existing.Description = desc; changed = true; }
                    if (existing.IconUrl != icon)     { existing.IconUrl = icon;     changed = true; }
                    if (existing.RequiredXP != required) { existing.RequiredXP = required; changed = true; }
                    if (changed) logger.LogInformation("Updated badge: {Badge}", name);
                }
            }
            await db.SaveChangesAsync();
        }
    }
}
