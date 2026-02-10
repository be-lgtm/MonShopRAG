using Mscc.GenerativeAI;
using MonShop.Data;
using Microsoft.EntityFrameworkCore;

namespace MonShop.Services
{
    public class ChatbotService
    {
        private readonly GoogleAI _gemini;
        private readonly ApplicationDbContext _context;

        // Constructeur : initialise Gemini et la base de données
        public ChatbotService(IConfiguration configuration, ApplicationDbContext context)
        {
            // Récupère la clé API depuis appsettings.json
            var apiKey = configuration["Gemini:ApiKey"];
            
            // Crée le client Google Gemini avec la clé
            _gemini = new GoogleAI(apiKey);
            
            // Garde une référence à la base de données
            _context = context;
        }

        // Méthode qui envoie un message à Gemini et récupère la réponse
        public async Task<string> GetResponseAsync(string userMessage)
        {
            try
            {
                // ÉTAPE 1 : Récupérer tous les produits de la base de données
                var products = await _context.Products.ToListAsync();
                
                // ÉTAPE 2 : Créer un texte avec la liste des produits
                string productsContext = "Produits disponibles dans la boutique MonShop :\n\n";
                foreach (var product in products)
                {
                    productsContext += $"- {product.Name} ({product.Category}) - {product.Price:C} - Stock: {product.Stock}\n";
                }

                // ÉTAPE 3 : Créer le prompt complet
                string fullPrompt = $@"Tu es un assistant virtuel intelligent pour MonShop, une boutique en ligne.

{productsContext}

TON RÔLE :
- Aide les clients à trouver des produits
- Réponds aux questions sur les prix et la disponibilité
- Recommande des produits selon leurs besoins
- Explique comment passer commande
- Sois amical, professionnel et serviable

RÈGLES :
- Réponds TOUJOURS en français
- Sois concis (maximum 3-4 phrases)
- Si un produit est demandé, donne son prix exact et son stock
- Si le stock est 0, dis que c'est en rupture de stock
- Ne parle QUE des produits qui existent dans la liste ci-dessus

QUESTION DU CLIENT :
{userMessage}

RÉPONSE :";

                // ÉTAPE 4 : Créer le modèle Gemini
               
                var model = _gemini.GenerativeModel("models/gemini-1.0-pro");



                // ÉTAPE 5 : Envoyer le prompt à Gemini
                var response = await model.GenerateContent(fullPrompt);

                // ÉTAPE 6 : Extraire et retourner le texte
                return response.Text ?? "Désolé, je n'ai pas pu générer de réponse.";


            }
            catch (Exception ex)
            {
                // En cas d'erreur, retourner un message d'erreur convivial
                return $"Désolé, une erreur s'est produite : {ex.Message}";
            }
        }
    }
}