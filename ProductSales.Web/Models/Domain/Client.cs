namespace ProductSales.Web.Models.Domain;

public abstract class Client
{
    public abstract decimal GetPrix(ProduitType produit);

    public decimal CalculerTotalPanier(Panier panier)
    {
        decimal total = 0;

        foreach (var ligne in panier.Lignes)
        {
            total += GetPrix(ligne.Produit) * ligne.Quantite;
        }

        return total;
    }
}
