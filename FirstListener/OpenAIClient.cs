using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AlteryxListener
{
    public class OpenAIClient
    {
        private readonly string _apiKey;
        private readonly string _endpoint = "https://api.openai.com/v1/chat/completions";

        public OpenAIClient(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<OpenAIResult> GetIntentAndEntities(string query)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

                var requestBody = new
                {
                    model = "gpt-4",
                    messages = new[]
                    {
                    new { role = "system", content = "You are an intent recognition assistant. Respond in JSON format with 'intent' and 'entities'." },
                    new { role = "user", content = query }
                }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_endpoint, content);
                var responseString = await response.Content.ReadAsStringAsync();

                // Extract JSON from the response
                var responseJson = JObject.Parse(responseString);
                var messageContent = responseJson["choices"]?[0]?["message"]?["content"]?.ToString();

                if (string.IsNullOrWhiteSpace(messageContent))
                {
                    throw new Exception("No response from OpenAI.");
                }

                var parsed = JObject.Parse(messageContent);

                return new OpenAIResult
                {
                    Intent = parsed["intent"]?.ToString(),
                    Entities = parsed["entities"] as JObject
                };
            }
        }
    }

    public class OpenAIResult
    {
        public string Intent { get; set; }
        public JObject Entities { get; set; }
    }

}
