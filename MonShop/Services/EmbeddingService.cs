using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace MonShop.Services
{
    /// <summary>
    /// Service pour transformer du texte en vecteurs (embeddings)
    /// </summary>
    public class EmbeddingService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public EmbeddingService(IConfiguration configuration)
        {
            _apiKey = configuration["Gemini:ApiKey"];
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Transforme un texte en vecteur numérique
        /// </summary>
        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            try
            {
                // Utiliser l'API Google Embedding
                var requestBody = new
                {
                    model = "models/text-embedding-004",
                    content = new
                    {
                        parts = new[] { new { text = text } }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = $"https://generativelanguage.googleapis.com/v1beta/models/text-embedding-004:embedContent?key={_apiKey}";
                var response = await _httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Erreur lors de la génération de l'embedding");
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(responseJson);

                // Extraire le vecteur
                var values = doc.RootElement
                    .GetProperty("embedding")
                    .GetProperty("values")
                    .EnumerateArray()
                    .Select(v => (float)v.GetDouble())
                    .ToArray();

                return values;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur embedding: {ex.Message}");
                return new float[768]; // Vecteur vide en cas d'erreur
            }
        }
    }
}
