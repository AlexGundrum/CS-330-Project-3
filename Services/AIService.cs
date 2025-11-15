using System.Text;
using System.Text.Json;
using VaderSharp2;
using Fall2025_Project3_ajgundrum.Models;

namespace Fall2025_Project3_ajgundrum.Services;

public interface IAIService
{
    Task<List<ReviewSentiment>> GenerateMovieReviewsAsync(string movieTitle, int count = 10);
    Task<List<TweetSentiment>> GenerateActorTweetsAsync(string actorName, int count = 20);
    string CalculateAverageSentiment(List<string> sentiments);
}

public class AIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly SentimentIntensityAnalyzer _sentimentAnalyzer;
    private readonly IConfiguration _configuration;

    public AIService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _sentimentAnalyzer = new SentimentIntensityAnalyzer();
    }

    public async Task<List<ReviewSentiment>> GenerateMovieReviewsAsync(string movieTitle, int count = 10)
    {
        var endpoint = _configuration["AzureOpenAI:Endpoint"];
        var apiKey = _configuration["AzureOpenAI:ApiKey"];
        var deployment = _configuration["AzureOpenAI:Deployment"];
        var apiVersion = _configuration["AzureOpenAI:ApiVersion"] ?? "2024-02-15-preview";
        
        var prompt = $"Generate {count} movie reviews for '{movieTitle}'. Each review should be 1-2 sentences. Format each review on a new line.";
        
        var requestBody = new
        {
            messages = new[] { new { role = "user", content = prompt } },
            max_tokens = 1000
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("api-key", apiKey);

        var apiUrl = $"{endpoint.TrimEnd('/')}/openai/deployments/{deployment}/chat/completions?api-version={apiVersion}";
        var response = await _httpClient.PostAsync(apiUrl, content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var responseObject = JsonSerializer.Deserialize<JsonElement>(responseContent);
        var reviewsText = responseObject.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
        
        var reviews = reviewsText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Take(count)
            .Select(review => new ReviewSentiment
            {
                Review = review.Trim(),
                Sentiment = AnalyzeSentiment(review.Trim())
            })
            .ToList();

        return reviews;
    }

    public async Task<List<TweetSentiment>> GenerateActorTweetsAsync(string actorName, int count = 20)
    {
        var endpoint = _configuration["AzureOpenAI:Endpoint"];
        var apiKey = _configuration["AzureOpenAI:ApiKey"];
        var deployment = _configuration["AzureOpenAI:Deployment"];
        var apiVersion = _configuration["AzureOpenAI:ApiVersion"] ?? "2024-02-15-preview";
        
        var prompt = $"Generate {count} tweets about actor '{actorName}'. Each tweet should be under 280 characters. Format each tweet on a new line.";
        
        var requestBody = new
        {
            messages = new[] { new { role = "user", content = prompt } },
            max_tokens = 1500
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("api-key", apiKey);

        var apiUrl = $"{endpoint.TrimEnd('/')}/openai/deployments/{deployment}/chat/completions?api-version={apiVersion}";
        var response = await _httpClient.PostAsync(apiUrl, content);
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var responseObject = JsonSerializer.Deserialize<JsonElement>(responseContent);
        var tweetsText = responseObject.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
        
        var tweets = tweetsText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Take(count)
            .Select(tweet => new TweetSentiment
            {
                Tweet = tweet.Trim(),
                Sentiment = AnalyzeSentiment(tweet.Trim())
            })
            .ToList();

        return tweets;
    }

    public string CalculateAverageSentiment(List<string> sentiments)
    {
        if (!sentiments.Any()) return "Neutral";

        var sentimentCounts = sentiments.GroupBy(s => s)
            .ToDictionary(g => g.Key, g => g.Count());

        var maxCount = sentimentCounts.Values.Max();
        var dominantSentiment = sentimentCounts.FirstOrDefault(kvp => kvp.Value == maxCount).Key;

        return dominantSentiment ?? "Neutral";
    }

    private string AnalyzeSentiment(string text)
    {
        var scores = _sentimentAnalyzer.PolarityScores(text);
        
        if (scores.Compound >= 0.05)
            return "Positive";
        else if (scores.Compound <= -0.05)
            return "Negative";
        else
            return "Neutral";
    }
}
