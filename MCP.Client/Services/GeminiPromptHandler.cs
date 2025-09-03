using ModelContextProtocol.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MCP.Client.Services
{
    public class GeminiPromptHandler
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        private const string Endpoint =
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent";

        public GeminiPromptHandler(string apiKey)
        {
            _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.DefaultRequestHeaders.Add("x-goog-api-key", _apiKey);
        }

        public async Task<string?> HandleServerMessagePromptAsync(PromptMessage message)
        {
            if (message.Content is not TextContentBlock textContent)
                return null;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n📩 Prompt from server:\n{textContent.Text}");
            Console.ResetColor();

            Console.Write("Would you like to run the above prompt? (y/n): ");
            var confirmation = Console.ReadLine();
            if (!string.Equals(confirmation, "y", StringComparison.OrdinalIgnoreCase))
                return null;

            // Build request payload
            var requestPayload = new
            {
                contents = new[]
                {
                new
                {
                    parts = new[]
                    {
                        new { text = textContent.Text }
                    }
                }
            }
            };

            var json = JsonSerializer.Serialize(requestPayload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(Endpoint, content);
            response.EnsureSuccessStatusCode();

            var resultJson = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<GeminiResponse>(resultJson);

            return result?.Candidates?[0]?.Content?.Parts?[0]?.Text;
        }


        private class GeminiResponse
        {
            [JsonPropertyName("candidates")]
            public Candidate[]? Candidates { get; set; }
        }

        private class Candidate
        {
            [JsonPropertyName("content")]
            public GeminiContent? Content { get; set; }
        }

        private class GeminiContent
        {
            [JsonPropertyName("parts")]
            public Part[]? Parts { get; set; }
        }

        private class Part
        {
            [JsonPropertyName("text")]
            public string? Text { get; set; }
        }

    }

}
