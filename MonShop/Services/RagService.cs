using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace MonShop.Services
{
    /// <summary>
    /// Service RAG principal qui orchestre tout
    /// </summary>
    public class RagService
    {
        private readonly EmbeddingService _embeddingService;
        private readonly VectorStoreService _vectorStore;
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public RagService(
            IConfiguration configuration,
            EmbeddingService embeddingService,
            VectorStoreService vectorStore)
        {
            _embeddingService = embeddingService;
            _vectorStore = vectorStore;
            _apiKey = configuration["Gemini:ApiKey"];
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Répondre à une question en utilisant RAG
        /// </summary>
        public async Task<string> AskQuestionAsync(string question)
        {
            // ÉTAPE 1: Transformer la question en vecteur
            var questionEmbedding = await _embeddingService.GetEmbeddingAsync(question);

            // ÉTAPE 2: Rechercher les documents les plus similaires
            var relevantDocs = _vectorStore.SearchSimilar(questionEmbedding, topK: 3);

            // ÉTAPE 3: Construire le contexte
            var context = string.Join("\n\n", relevantDocs.Select((doc, i) =>
                $"[Document {i + 1}]\nTitre: {doc.Title}\n{doc.Content}"));

            // ÉTAPE 4: Construire le prompt enrichi
            var prompt = $@"Tu es l'assistant MonShop. Réponds en français et sois précis.

CONTEXTE (informations vérifiées) :
{context}

QUESTION :
{question}

INSTRUCTIONS :
- Utilise UNIQUEMENT les informations du contexte ci-dessus
- Si l'information n'est pas dans le contexte, dis-le clairement
- Cite les documents utilisés ([Document 1], [Document 2], etc.)
- Sois concis et précis";

            // ÉTAPE 5: Envoyer à Gemini
            var response = await CallGeminiAsync(prompt);

            return response;
        }

        /// <summary>
        /// Appeler l'API Gemini
        /// </summary>
        private async Task<string> CallGeminiAsync(string prompt)
        {
            var requestBody = new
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

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                return "Erreur lors de la génération de la réponse.";
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(responseJson);

            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text ?? "Aucune réponse générée.";
        }
    }
}