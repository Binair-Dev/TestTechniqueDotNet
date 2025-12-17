namespace ProductSales.Web.Models.Domain;

public class Panier
{
    public List<LignePanier> Lignes { get; } = new();

    public void AjouterProduit(ProduitType produit, int quantite)
    {
        if (quantite <= 0)
            return;

        var ligneExistante = Lignes.Find(l => l.Produit == produit);
        if (ligneExistante != null)
        {
            ligneExistante.Quantite += quantite;
        }
        else
        {
            Lignes.Add(new LignePanier(produit, quantite));
        }
    }
}

public class LignePanier
{
    public ProduitType Produit { get; }
    public int Quantite { get; set; }

    public LignePanier(ProduitType produit, int quantite)
    {
        Produit = produit;
        Quantite = quantite;
    }
}
