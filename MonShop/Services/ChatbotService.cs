using MonShop.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace MonShop.Services
{
    public class ChatbotService
    {
        private readonly string _apiKey;
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly RagService _ragService; // ✨ NOUVEAU

        public ChatbotService(
            IConfiguration configuration,
            ApplicationDbContext context,
            RagService ragService) // ✨ NOUVEAU
        {
            _apiKey = configuration["Gemini:ApiKey"];
            _context = context;
            _httpClient = new HttpClient();
            _ragService = ragService; // ✨ NOUVEAU
        }

        public async Task<string> GetResponseAsync(string userMessage)
        {
            try
            {
                // ✨ UTILISER RAG POUR LES QUESTIONS GÉNÉRALES
                if (IsGeneralQuestion(userMessage))
                {
                    return await _ragService.AskQuestionAsync(userMessage);
                }

                // SINON, utiliser l'ancienne méthode avec les produits
                var products = await _context.Products.ToListAsync();

                string productsContext = "Produits disponibles :\n";
                foreach (var product in products)
                {
                    productsContext += $"- {product.Name} ({product.Category}) - {product.Price:C} - Stock: {product.Stock}\n";
                }

                string fullPrompt = $@"Tu es un assistant MonShop. Réponds en français, sois concis.

{productsContext}

Question: {userMessage}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = fullPrompt }
                            }
                        }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
                var response = await _httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return $"❌ Erreur API : {error}";
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(responseJson);

                var text = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return text ?? "Pas de réponse générée.";
            }
            catch (Exception ex)
            {
                return $"❌ Erreur : {ex.Message}";
            }
        }

        /// <summary>
        /// Détermine si la question est générale (FAQ, politique, etc.)
        /// </summary>
        private bool IsGeneralQuestion(string message)
        {
            var keywords = new[]
            {
                "retour", "livraison", "paiement", "service client",
                "contact", "politique", "garantie", "comment", "pourquoi"
            };

            return keywords.Any(k => message.ToLower().Contains(k));
        }
    }
}