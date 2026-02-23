namespace MonShop.Models
{
    /// <summary>
    /// Représente un document avec son embedding (vecteur)
    /// </summary>
    public class Document
    {
        public int Id { get; set; }
        public string Title { get; set; }           // Titre du document
        public string Content { get; set; }         // Contenu textuel
        public string Category { get; set; }        // FAQ, Produit, Politique, etc.
        public float[] Embedding { get; set; }      // Vecteur numérique
        public DateTime CreatedAt { get; set; }
    }
}