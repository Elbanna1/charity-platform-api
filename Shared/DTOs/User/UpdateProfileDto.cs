using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.User
{
    public class UpdateProfileDto
    {
        // All optional — partial updates: e.g. only the image, or only the name.
        // Non-nullable strings would trip the implicit [Required] from <Nullable>enable</Nullable>.
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public IFormFile? ProfileImage { get; set; }
    }
}
