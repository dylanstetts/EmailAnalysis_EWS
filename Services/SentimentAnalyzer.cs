using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EWSEmailAnalyzer.Services
{
    public class SentimentAnalyzer
    {
        // Positive words and phrases
        private static readonly string[] PositiveWords = new[]
        {
            "excellent", "great", "wonderful", "fantastic", "amazing", "good", "nice", "pleasant",
            "happy", "delighted", "pleased", "thank", "thanks", "appreciate", "love", "perfect",
            "awesome", "brilliant", "outstanding", "superb", "fabulous", "terrific", "splendid",
            "marvelous", "impressive", "helpful", "friendly", "kind", "beautiful", "best",
            "congratulations", "excited", "enjoy", "glad", "success", "successful", "well done"
        };

        // Negative words and phrases
        private static readonly string[] NegativeWords = new[]
        {
            "terrible", "awful", "horrible", "bad", "poor", "worst", "hate", "angry", "disappointed",
            "frustrating", "annoying", "upset", "sad", "unfortunate", "problem", "issue", "error",
            "fail", "failure", "broken", "wrong", "difficult", "hard", "concern", "worried",
            "unacceptable", "ridiculous", "pathetic", "useless", "disaster", "mess", "complicated",
            "confusing", "urgent", "critical", "serious", "warning", "complaint"
        };

        // Very positive intensifiers
        private static readonly string[] VeryPositiveWords = new[]
        {
            "absolutely", "extremely", "incredibly", "very happy", "so happy", "really appreciate",
            "very pleased", "extremely helpful", "absolutely fantastic", "truly amazing"
        };

        // Very negative intensifiers
        private static readonly string[] VeryNegativeWords = new[]
        {
            "absolutely terrible", "extremely disappointed", "very upset", "completely unacceptable",
            "totally broken", "really angry", "very frustrated", "extremely poor"
        };

        public SentimentResult AnalyzeSentiment(string subject, string body)
        {
            string combinedText = $"{subject} {body}".ToLower();
            
            int positiveScore = 0;
            int negativeScore = 0;

            // Count very positive phrases (worth 3 points each)
            foreach (var phrase in VeryPositiveWords)
            {
                positiveScore += CountOccurrences(combinedText, phrase) * 3;
            }

            // Count very negative phrases (worth 3 points each)
            foreach (var phrase in VeryNegativeWords)
            {
                negativeScore += CountOccurrences(combinedText, phrase) * 3;
            }

            // Count positive words (worth 1 point each)
            foreach (var word in PositiveWords)
            {
                positiveScore += CountOccurrences(combinedText, word);
            }

            // Count negative words (worth 1 point each)
            foreach (var word in NegativeWords)
            {
                negativeScore += CountOccurrences(combinedText, word);
            }

            // Check for politeness indicators
            if (combinedText.Contains("please") || combinedText.Contains("kindly"))
                positiveScore += 1;

            // Check for exclamation marks (can be positive or negative depending on context)
            int exclamations = combinedText.Count(c => c == '!');
            if (positiveScore > negativeScore)
                positiveScore += exclamations / 2;
            else
                negativeScore += exclamations / 2;

            // Check for questions (neutral to slightly positive)
            int questions = combinedText.Count(c => c == '?');
            if (questions > 3)
                negativeScore += 1; // Too many questions might indicate confusion

            // Calculate final score (1-10 scale)
            int finalScore = CalculateFinalScore(positiveScore, negativeScore);

            return new SentimentResult
            {
                Score = finalScore,
                PositiveIndicators = positiveScore,
                NegativeIndicators = negativeScore,
                Description = GetScoreDescription(finalScore)
            };
        }

        private int CountOccurrences(string text, string word)
        {
            string pattern = $@"\b{Regex.Escape(word)}\b";
            return Regex.Matches(text, pattern, RegexOptions.IgnoreCase).Count;
        }

        private int CalculateFinalScore(int positiveScore, int negativeScore)
        {
            // Base score is 5 (neutral)
            int baseScore = 5;
            
            // Calculate net sentiment
            int netSentiment = positiveScore - negativeScore;

            // Scale the net sentiment to fit within 1-10 range
            // Each point of net sentiment adds/subtracts 0.5 from base score
            double calculatedScore = baseScore + (netSentiment * 0.5);

            // Clamp to 1-10 range
            int finalScore = (int)Math.Round(Math.Max(1, Math.Min(10, calculatedScore)));

            return finalScore;
        }

        private string GetScoreDescription(int score)
        {
            return score switch
            {
                10 => "Extremely Friendly",
                9 => "Very Friendly",
                8 => "Friendly",
                7 => "Somewhat Friendly",
                6 => "Slightly Positive",
                5 => "Neutral",
                4 => "Slightly Negative",
                3 => "Somewhat Unfriendly",
                2 => "Unfriendly",
                1 => "Very Unfriendly",
                _ => "Unknown"
            };
        }
    }

    public class SentimentResult
    {
        public int Score { get; set; }
        public int PositiveIndicators { get; set; }
        public int NegativeIndicators { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
