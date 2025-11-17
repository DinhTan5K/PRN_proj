using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services
{
    public class GeminiService
    {
        private readonly string _apiKey;
        private readonly string _modelName;
        private readonly HttpClient _http = new HttpClient();

        public GeminiService()
        {
            var config = ConfigLoader.Load();
            _apiKey = config["GoogleApiKey"];
            _modelName = config["GeminiModelName"];
        }

        public async Task<string> AskAsync(string prompt)
        {
            string url =
                $"https://generativelanguage.googleapis.com/v1beta/models/{_modelName}:generateContent?key={_apiKey}";

            var body = new
            {
                contents = new[]
                {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
            };

            string json = JsonSerializer.Serialize(body);

            var res = await _http.PostAsync(
                url,
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            string resp = await res.Content.ReadAsStringAsync();

            try
            {
                using var doc = JsonDocument.Parse(resp);
                return doc.RootElement
                          .GetProperty("candidates")[0]
                          .GetProperty("content")
                          .GetProperty("parts")[0]
                          .GetProperty("text")
                          .GetString() ?? "(empty)";
            }
            catch
            {
                return "❌ AI ERROR:\n" + resp;
            }
        }
    }
}
