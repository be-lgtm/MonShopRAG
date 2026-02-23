using MonShop.Models;

namespace MonShop.Services
{
    /// <summary>
    /// Service pour stocker et rechercher des documents
    /// Version simple : stockage en mémoire
    /// </summary>
    public class VectorStoreService
    {
        private List<Document> _documents = new List<Document>();

        /// <summary>
        /// Ajouter un document au store
        /// </summary>
        public void AddDocument(Document document)
        {
            _documents.Add(document);
        }

        /// <summary>
        /// Rechercher les documents les plus similaires
        /// </summary>
        public List<Document> SearchSimilar(float[] queryEmbedding, int topK = 3)
        {
            var similarities = new List<(Document doc, double similarity)>();

            foreach (var doc in _documents)
            {
                // Calculer la similarité cosinus
                double similarity = CalculateCosineSimilarity(queryEmbedding, doc.Embedding);
                similarities.Add((doc, similarity));
            }

            // Trier par similarité décroissante et prendre les top K
            return similarities
                .OrderByDescending(x => x.similarity)
                .Take(topK)
                .Select(x => x.doc)
                .ToList();
        }

        /// <summary>
        /// Calcul de la similarité cosinus entre deux vecteurs
        /// </summary>
        private double CalculateCosineSimilarity(float[] vectorA, float[] vectorB)
        {
            if (vectorA.Length != vectorB.Length)
                return 0;

            double dotProduct = 0;
            double magnitudeA = 0;
            double magnitudeB = 0;

            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
                magnitudeA += vectorA[i] * vectorA[i];
                magnitudeB += vectorB[i] * vectorB[i];
            }

            magnitudeA = Math.Sqrt(magnitudeA);
            magnitudeB = Math.Sqrt(magnitudeB);

            if (magnitudeA == 0 || magnitudeB == 0)
                return 0;

            return dotProduct / (magnitudeA * magnitudeB);
        }

        /// <summary>
        /// Obtenir tous les documents
        /// </summary>
        public List<Document> GetAllDocuments()
        {
            return _documents;
        }
    }
}