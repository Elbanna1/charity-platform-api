using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Volunteering
{
      public class CertificateDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string OpportunityTitle { get; set; } = string.Empty;
        public DateTime IssuedAt { get; set; }
    }
}
