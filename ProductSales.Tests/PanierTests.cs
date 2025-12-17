using ProductSales.Web.Models.Domain;
using Xunit;

namespace ProductSales.Tests;

public class PanierTests
{
    [Fact]
    public void AjouterProduit_NouveauProduit_AjouteLigne()
    {
        var panier = new Panier();

        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, 2);

        Assert.Single(panier.Lignes);
        Assert.Equal(ProduitType.SmartphoneHautDeGamme, panier.Lignes[0].Produit);
        Assert.Equal(2, panier.Lignes[0].Quantite);
    }

    [Fact]
    public void AjouterProduit_ProduitExistant_IncrementeQuantite()
    {
        var panier = new Panier();
        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, 2);

        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, 3);

        Assert.Single(panier.Lignes);
        Assert.Equal(5, panier.Lignes[0].Quantite);
    }

    [Fact]
    public void AjouterProduit_PlusieursProduitsDistincts_CreeePlusieursLignes()
    {
        var panier = new Panier();

        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, 1);
        panier.AjouterProduit(ProduitType.SmartphoneMilieuDeGamme, 2);
        panier.AjouterProduit(ProduitType.OrdinateurPortable, 3);

        Assert.Equal(3, panier.Lignes.Count);
    }

    [Fact]
    public void AjouterProduit_QuantiteZero_NAjoutePas()
    {
        var panier = new Panier();

        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, 0);

        Assert.Empty(panier.Lignes);
    }

    [Fact]
    public void AjouterProduit_QuantiteNegative_NAjoutePas()
    {
        var panier = new Panier();

        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, -5);

        Assert.Empty(panier.Lignes);
    }
}
