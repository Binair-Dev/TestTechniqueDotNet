using ProductSales.Web.Models.Domain;
using Xunit;

namespace ProductSales.Tests;

public class ClientParticulierTests
{
    private readonly ClientParticulier _client = new();

    [Fact]
    public void GetPrix_SmartphoneHautDeGamme_Returns1500()
    {
        var prix = _client.GetPrix(ProduitType.SmartphoneHautDeGamme);

        Assert.Equal(1500m, prix);
    }

    [Fact]
    public void GetPrix_SmartphoneMilieuDeGamme_Returns800()
    {
        var prix = _client.GetPrix(ProduitType.SmartphoneMilieuDeGamme);

        Assert.Equal(800m, prix);
    }

    [Fact]
    public void GetPrix_OrdinateurPortable_Returns1200()
    {
        var prix = _client.GetPrix(ProduitType.OrdinateurPortable);

        Assert.Equal(1200m, prix);
    }

    [Fact]
    public void CalculerTotalPanier_PanierAvecPlusieursQuantites_CalculCorrect()
    {
        var panier = new Panier();
        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, 2);
        panier.AjouterProduit(ProduitType.SmartphoneMilieuDeGamme, 3);
        panier.AjouterProduit(ProduitType.OrdinateurPortable, 1);

        var total = _client.CalculerTotalPanier(panier);

        // 2 * 1500 + 3 * 800 + 1 * 1200 = 3000 + 2400 + 1200 = 6600
        Assert.Equal(6600m, total);
    }

    [Fact]
    public void CalculerTotalPanier_PanierVide_RetourneZero()
    {
        var panier = new Panier();

        var total = _client.CalculerTotalPanier(panier);

        Assert.Equal(0m, total);
    }
}
