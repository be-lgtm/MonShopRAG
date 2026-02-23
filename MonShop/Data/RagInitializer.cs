using MonShop.Models;
using MonShop.Services;

namespace MonShop.Data
{
    /// <summary>
    /// Initialise la base de documents RAG
    /// </summary>
    public static class RagInitializer
    {
        public static async Task InitializeAsync(
            VectorStoreService vectorStore,
            EmbeddingService embeddingService)
        {
            // Si déjà initialisé, on sort
            if (vectorStore.GetAllDocuments().Any())
                return;

            // Documents à ajouter
            var documentsToAdd = new[]
            {
                new Document
                {
                    Title = "Politique de retour",
                    Content = @"MonShop accepte les retours dans les 30 jours suivant la réception 
                               de votre commande. Le produit doit être dans son emballage d'origine, 
                               non utilisé et en parfait état. Le remboursement sera effectué sous 
                               5 à 7 jours ouvrables sur le moyen de paiement original.",
                    Category = "Politique"
                },
                new Document
                {
                    Title = "Livraison et frais",
                    Content = @"Livraison gratuite pour toute commande de 50€ ou plus. 
                               Livraison standard (3-5 jours) : 4.99€
                               Livraison express (1-2 jours) : 9.99€
                               Nous livrons partout au Maroc.",
                    Category = "Livraison"
                },
                new Document
                {
                    Title = "iPhone 15 Pro - Caractéristiques",
                    Content = @"L'iPhone 15 Pro dispose d'un écran Super Retina XDR de 6.1 pouces, 
                               de la puce A17 Pro, d'un système de caméra Pro triple objectif 
                               (48MP principal + 12MP ultra grand-angle + 12MP téléobjectif 3x). 
                               Disponible en 128GB, 256GB, 512GB et 1TB. 
                               Prix à partir de 1199€.",
                    Category = "Produit"
                },
                new Document
                {
                    Title = "Service client",
                    Content = @"Notre service client est disponible du lundi au vendredi de 9h à 18h.
                               Email: contact@monshop.ma
                               Téléphone: +212 5 22 XX XX XX
                               Chat en ligne disponible sur le site.
                               Temps de réponse moyen : 2 heures.",
                    Category = "Support"
                },
                new Document
                {
                    Title = "Modes de paiement",
                    Content = @"MonShop accepte les modes de paiement suivants :
                               - Carte bancaire (Visa, Mastercard)
                               - Paiement à la livraison (cash)
                               - Virement bancaire
                               - Paiement mobile (M-Wallet)
                               Tous les paiements en ligne sont sécurisés SSL.",
                    Category = "Paiement"
                }
            };

            // Générer les embeddings et ajouter au store
            foreach (var doc in documentsToAdd)
            {
                Console.WriteLine($"Génération embedding pour: {doc.Title}");
                doc.Embedding = await embeddingService.GetEmbeddingAsync(doc.Content);
                doc.CreatedAt = DateTime.Now;
                vectorStore.AddDocument(doc);
            }

            Console.WriteLine($"✅ {documentsToAdd.Length} documents initialisés avec RAG");
        }
    }
}