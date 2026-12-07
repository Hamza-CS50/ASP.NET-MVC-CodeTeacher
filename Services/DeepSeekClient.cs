using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CodeTeacher.Config;

namespace CodeTeacher.Services
{
    // DeepSeek se baat karne ka saara kaam yahan hota hai.
    public static class DeepSeekClient
    {
        static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };

        public static async Task<string> AskAsync(string fileName, string code)
        {
            try
            {
                var body = new
                {
                    model = Secrets.Model,
                    stream = false,
                    messages = new object[]
                    {
                        new { role = "system", content = Secrets.SystemPrompt },
                        new { role = "user",   content = "File: " + fileName + "\n\n" + code }
                    }
                };

                var req = new HttpRequestMessage(HttpMethod.Post, Secrets.Url);
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Secrets.ApiKey);
                req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

                var res = await Http.SendAsync(req);
                var json = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                    return "ERROR " + (int)res.StatusCode + ": " + json;

                using var doc = JsonDocument.Parse(json);
                return doc.RootElement.GetProperty("choices")[0]
                          .GetProperty("message").GetProperty("content").GetString();
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}
