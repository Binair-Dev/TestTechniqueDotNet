using ProductSales.Web.Models.Domain;
using Xunit;

namespace ProductSales.Tests;

public class ClientProfessionnelTests
{
    [Fact]
    public void GetPrix_CaInferieur10M_SmartphoneHautDeGamme_Returns1150()
    {
        var client = new ClientProfessionnel(5_000_000m);

        var prix = client.GetPrix(ProduitType.SmartphoneHautDeGamme);

        Assert.Equal(1150m, prix);
    }

    [Fact]
    public void GetPrix_CaInferieur10M_SmartphoneMilieuDeGamme_Returns600()
    {
        var client = new ClientProfessionnel(5_000_000m);

        var prix = client.GetPrix(ProduitType.SmartphoneMilieuDeGamme);

        Assert.Equal(600m, prix);
    }

    [Fact]
    public void GetPrix_CaInferieur10M_OrdinateurPortable_Returns1000()
    {
        var client = new ClientProfessionnel(5_000_000m);

        var prix = client.GetPrix(ProduitType.OrdinateurPortable);

        Assert.Equal(1000m, prix);
    }

    [Fact]
    public void GetPrix_CaSuperieurOuEgal10M_SmartphoneHautDeGamme_Returns1000()
    {
        var client = new ClientProfessionnel(10_000_000m);

        var prix = client.GetPrix(ProduitType.SmartphoneHautDeGamme);

        Assert.Equal(1000m, prix);
    }

    [Fact]
    public void GetPrix_CaSuperieurOuEgal10M_SmartphoneMilieuDeGamme_Returns550()
    {
        var client = new ClientProfessionnel(10_000_000m);

        var prix = client.GetPrix(ProduitType.SmartphoneMilieuDeGamme);

        Assert.Equal(550m, prix);
    }

    [Fact]
    public void GetPrix_CaSuperieurOuEgal10M_OrdinateurPortable_Returns900()
    {
        var client = new ClientProfessionnel(10_000_000m);

        var prix = client.GetPrix(ProduitType.OrdinateurPortable);

        Assert.Equal(900m, prix);
    }

    [Fact]
    public void GetPrix_CaTresSuperieur10M_UtiliseTarifsGrandCompte()
    {
        var client = new ClientProfessionnel(50_000_000m);

        Assert.Equal(1000m, client.GetPrix(ProduitType.SmartphoneHautDeGamme));
        Assert.Equal(550m, client.GetPrix(ProduitType.SmartphoneMilieuDeGamme));
        Assert.Equal(900m, client.GetPrix(ProduitType.OrdinateurPortable));
    }

    [Fact]
    public void GetPrix_CaExactement10M_UtiliseTarifsGrandCompte()
    {
        var client = new ClientProfessionnel(10_000_000m);

        Assert.Equal(1000m, client.GetPrix(ProduitType.SmartphoneHautDeGamme));
    }

    [Fact]
    public void GetPrix_CaJusteEnDessous10M_UtiliseTarifsPetitCompte()
    {
        var client = new ClientProfessionnel(9_999_999.99m);

        Assert.Equal(1150m, client.GetPrix(ProduitType.SmartphoneHautDeGamme));
    }

    [Fact]
    public void CalculerTotalPanier_ProInferieur10M_CalculCorrect()
    {
        var client = new ClientProfessionnel(5_000_000m);
        var panier = new Panier();
        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, 2);
        panier.AjouterProduit(ProduitType.SmartphoneMilieuDeGamme, 3);
        panier.AjouterProduit(ProduitType.OrdinateurPortable, 1);

        var total = client.CalculerTotalPanier(panier);

        // 2 * 1150 + 3 * 600 + 1 * 1000 = 2300 + 1800 + 1000 = 5100
        Assert.Equal(5100m, total);
    }

    [Fact]
    public void CalculerTotalPanier_ProSuperieur10M_CalculCorrect()
    {
        var client = new ClientProfessionnel(15_000_000m);
        var panier = new Panier();
        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, 2);
        panier.AjouterProduit(ProduitType.SmartphoneMilieuDeGamme, 3);
        panier.AjouterProduit(ProduitType.OrdinateurPortable, 1);

        var total = client.CalculerTotalPanier(panier);

        // 2 * 1000 + 3 * 550 + 1 * 900 = 2000 + 1650 + 900 = 4550
        Assert.Equal(4550m, total);
    }
}
