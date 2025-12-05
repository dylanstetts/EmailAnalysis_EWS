using System;

namespace EWSEmailAnalyzer.Models
{
    public class EmailSentimentResult
    {
        public string Subject { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public DateTime ReceivedDate { get; set; }
        public int SentimentScore { get; set; }
        public string SentimentDescription { get; set; } = string.Empty;
        public int PositiveIndicators { get; set; }
        public int NegativeIndicators { get; set; }
        public string BodyPreview { get; set; } = string.Empty;
    }
}
