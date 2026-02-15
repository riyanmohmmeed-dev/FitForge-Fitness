using System.Net.Http.Json;
using System.Text.Json;
using FitForge.Core.Enums;
using FitForge.Core.Interfaces;
using Microsoft.Extensions.Options;

namespace FitForge.Infrastructure.Services;

public class OpenAiOptions
{
    public const string Section = "OpenAI";
    public string? ApiKey { get; set; }
    public string Model { get; set; } = "gpt-4o-mini";
    public string BaseUrl { get; set; } = "https://api.openai.com/v1/";
}

public class FitForgeAiService : IFitForgeAiService
{
    private readonly HttpClient _http;
    private readonly OpenAiOptions _options;

    public FitForgeAiService(HttpClient http, IOptions<OpenAiOptions> options)
    {
        _http = http;
        _options = options.Value;
        if (!string.IsNullOrEmpty(_options.ApiKey))
        {
            _http.BaseAddress = new Uri(_options.BaseUrl);
            _http.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.ApiKey);
        }
    }

    public async Task<AiWorkoutRecommendation> GetPersonalizedWorkoutAsync(BodyPart bodyPart, string? userGoal, string? fitnessLevel, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_options.ApiKey))
            return new AiWorkoutRecommendation
            {
                Summary = "Connect your OpenAI API key in settings to get AI-powered workout plans.",
                Plan = $"Focus on {bodyPart}: 3–4 exercises, 3–4 sets of 8–12 reps. Rest 60–90 sec between sets.",
                Tips = "Warm up 5–10 min. Progressive overload: add weight or reps over time."
            };

        var prompt = $$"""
        You are a certified fitness coach. In JSON only, reply with: "summary" (2 sentences), "plan" (bullet list of 4-5 exercises for {{bodyPart}} with sets/reps), "tips" (3 short tips).
        User goal: {{userGoal ?? "general fitness"}}. Level: {{fitnessLevel ?? "intermediate"}}.
        """;

        var result = await CallOpenAiAsync(prompt, ct);
        return ParseWorkoutResult(result);
    }

    public async Task<AiDietRecommendation> GetPersonalizedDietAsync(double? heightCm, double? weightKg, int? calorieGoal, string? dietaryPreference, string? allergiesAndHealth = null, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_options.ApiKey))
            return new AiDietRecommendation
            {
                Summary = "Add your OpenAI API key for personalized diet plans.",
                DailyPlan = "Breakfast: protein + whole grains. Lunch: lean protein + veggies. Dinner: similar. Snacks: nuts, fruit.",
                Tips = "Eat protein at each meal. Stay hydrated. Limit processed foods."
            };

        var healthPart = string.IsNullOrWhiteSpace(allergiesAndHealth) ? "" : $"\nIMPORTANT - Real-world diet constraints: {allergiesAndHealth}. Avoid allergens entirely. For diabetes: low GI, controlled carbs. For hypertension: low sodium. Tailor every meal to these.";
        var prompt = $$"""
        You are a nutritionist. Reply in JSON only: "summary", "daily_plan" (3 meals + snacks with rough macros), "tips" (3 tips).
        Metrics: height {{heightCm}}cm, weight {{weightKg}}kg, calorie goal {{calorieGoal}} kcal/day. Preference: {{dietaryPreference ?? "none"}}.{{healthPart}}
        """;

        var result = await CallOpenAiAsync(prompt, ct);
        return ParseDietResult(result);
    }

    public async Task<string> GetBmiAdviceAsync(double bmi, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_options.ApiKey))
            return bmi < 18.5 ? "Consider eating more nutrient-dense foods." : bmi > 25 ? "Focus on balanced diet and activity." : "Your BMI is in the healthy range. Keep it up!";

        var prompt = $"Based on BMI {bmi:F1}, give 2-3 short, encouraging health tips in one paragraph. No JSON.";
        return await CallOpenAiAsync(prompt, ct) ?? "";
    }

    private async Task<string?> CallOpenAiAsync(string prompt, CancellationToken ct)
    {
        var payload = new { model = _options.Model, messages = new[] { new { role = "user", content = prompt } }, max_tokens = 500 };
        var response = await _http.PostAsJsonAsync("chat/completions", payload, ct);
        response.EnsureSuccessStatusCode();
        var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
    }

    private static AiWorkoutRecommendation ParseWorkoutResult(string? content)
    {
        if (string.IsNullOrWhiteSpace(content)) return new AiWorkoutRecommendation();
        var json = ExtractJson(content);
        try
        {
            var root = JsonDocument.Parse(json).RootElement;
            return new AiWorkoutRecommendation
            {
                Summary = root.TryGetProperty("summary", out var s) ? s.GetString() ?? "" : "",
                Plan = root.TryGetProperty("plan", out var p) ? p.GetString() ?? "" : content,
                Tips = root.TryGetProperty("tips", out var t) ? t.GetString() ?? "" : ""
            };
        }
        catch { return new AiWorkoutRecommendation { Summary = content, Plan = "", Tips = "" }; }
    }

    private static AiDietRecommendation ParseDietResult(string? content)
    {
        if (string.IsNullOrWhiteSpace(content)) return new AiDietRecommendation();
        var json = ExtractJson(content);
        try
        {
            var root = JsonDocument.Parse(json).RootElement;
            return new AiDietRecommendation
            {
                Summary = root.TryGetProperty("summary", out var s) ? s.GetString() ?? "" : "",
                DailyPlan = root.TryGetProperty("daily_plan", out var d) ? d.GetString() ?? "" : content,
                Tips = root.TryGetProperty("tips", out var t) ? t.GetString() ?? "" : ""
            };
        }
        catch { return new AiDietRecommendation { Summary = content, DailyPlan = "", Tips = "" }; }
    }

    private static string ExtractJson(string s)
    {
        var start = s.IndexOf('{');
        var end = s.LastIndexOf('}');
        return start >= 0 && end > start ? s[start..(end + 1)] : s;
    }
}
