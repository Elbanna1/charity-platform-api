using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Admin
{
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalOrganizations { get; set; }
        public int ActiveCampaigns { get; set; }
        public decimal TotalPlatformDonations { get; set; }
        public int PendingBeneficiaryRequests { get; set; }
    }
}
