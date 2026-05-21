using Newtonsoft.Json;
using System.Text;

namespace FinanceAI.Services
{
    public class OpenAIService
    {
        private readonly string apiKey = "API_KEY";

        public async Task<string> AnalyzeExpense(string text)
        {
            using var client = new HttpClient();

            client.DefaultRequestHeaders.Add(
                "Authorization",
                $"Bearer {apiKey}");

            var body = new
            {
                model = "gpt-4o-mini",
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = text
                    }
                }
            };

            var json = JsonConvert.SerializeObject(body);

            var response = await client.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"));

            var result =
                await response.Content.ReadAsStringAsync();

            dynamic data =
                JsonConvert.DeserializeObject(result);

            return data.choices[0].message.content.ToString();
        }
    }
}