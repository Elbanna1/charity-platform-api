using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    // Four actors. A "User" can both donate and volunteer.
    // "Beneficiary" is an individual person; "Organization" is a charity/group.
    // Numeric values are aligned with the frontend ROLE_TO_NUMERIC map.
    public enum UserRole
    {
        Admin = 0,
        User = 1,
        Beneficiary = 2,
        Organization = 3
    }

    // Campaigns are shown to users based on their type.
    public enum CampaignType
    {
        Donation = 0,
        Volunteer = 1
    }
}

