// ============================================================
// ARTICLE DTOs
// ============================================================
namespace SharedDTO.Models
{
    public class ArticleDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public int Quantite { get; set; }
        public DateTime DateCreation { get; set; }
    }

    public class CreerArticleDto
    {
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public int Quantite { get; set; }
    }

    public class ModifierArticleDto
    {
        public string? Nom { get; set; }
        public string? Description { get; set; }
        public decimal? Prix { get; set; }
        public int? Quantite { get; set; }
    }

    public class ArticleStockDto
    {
        public int ArticleId { get; set; }
        public int NouvelleQuantite { get; set; }
    }

    // ============================================================
    // PANIER DTOs
    // ============================================================
    public class PanierItem
    {
        public int ArticleId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public int Quantite { get; set; }
        public decimal Total => Prix * Quantite;
    }

    public class PanierResponseDto
    {
        public string PanierId { get; set; } = string.Empty;
        public List<PanierItem> Items { get; set; } = new();
        public int NombreArticles => Items.Sum(i => i.Quantite);
        public decimal MontantTotal => Items.Sum(i => i.Total);
        public decimal Total => MontantTotal;
        public DateTime DerniereModification { get; set; }
    }

    public class AjouterArticleDto
    {
        public int ArticleId { get; set; }
        public int Quantite { get; set; } = 1;
        public string Nom { get; set; } = string.Empty;
        public decimal Prix { get; set; }
    }

    // ✅ DTO CORRIGÉ pour la modification de quantité
    public class ModifierQuantiteDto
    {
        public int ArticleId { get; set; }
        public int NouvelleQuantite { get; set; }
    }

    // ============================================================
    // COMMANDE DTOs
    // ============================================================
    public class CommandeDto
    {
        public int Id { get; set; }
        public string NumeroCommande { get; set; } = string.Empty;
        public DateTime DateCommande { get; set; }
        public decimal MontantTotal { get; set; }
        public string Statut { get; set; } = string.Empty;
        public List<CommandeItemDto> Items { get; set; } = new();
    }

    public class CommandeItemDto
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string NomArticle { get; set; } = string.Empty;
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }
        public decimal SousTotal { get; set; }
    }

    public class CommandeItemCreationDto
    {
        public int ArticleId { get; set; }
        public string NomArticle { get; set; } = string.Empty;
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }
    }

    public class CreerCommandeDto
    {
        public List<CommandeItemCreationDto> Items { get; set; } = new();
    }

    public class CommandeResponseDto
    {
        public bool Succes { get; set; }
        public string Message { get; set; } = string.Empty;
        public CommandeDto? Commande { get; set; }
    }
}