using System;
using System.Collections.Generic;

namespace Shared.DTOs.AI
{
    public class AIAnalysisResponseDto
    {
        public string Summary { get; set; } = string.Empty;
        public string Analysis { get; set; } = string.Empty; // Alias or detailed analysis
        public double RiskScore { get; set; } // 0-100 for fraud detection
        public string UrgencyLevel { get; set; } = "Medium"; // Low, Medium, High, Emergency
        public List<string> SuggestedActions { get; set; } = new();
        public bool IsFake { get; set; }
    }
}
