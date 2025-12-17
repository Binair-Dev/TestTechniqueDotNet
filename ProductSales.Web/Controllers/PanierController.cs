using Microsoft.AspNetCore.Mvc;
using ProductSales.Web.Models.Domain;
using ProductSales.Web.ViewModels;

namespace ProductSales.Web.Controllers;

public class PanierController : Controller
{
    public IActionResult Index()
    {
        return View(new PanierViewModel());
    }

    [HttpPost]
    public IActionResult Calculer(PanierViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var client = CreerClient(model);
        var panier = CreerPanier(model);

        model.MontantTotal = client.CalculerTotalPanier(panier);
        model.DetailsPrix = new Dictionary<string, decimal>
        {
            { "Smartphone haut de gamme", client.GetPrix(ProduitType.SmartphoneHautDeGamme) },
            { "Smartphone milieu de gamme", client.GetPrix(ProduitType.SmartphoneMilieuDeGamme) },
            { "Ordinateur portable", client.GetPrix(ProduitType.OrdinateurPortable) }
        };

        return View("Index", model);
    }

    private static Client CreerClient(PanierViewModel model)
    {
        return model.TypeClient == "Professionnel"
            ? new ClientProfessionnel(model.ChiffreAffairesAnnuel ?? 0)
            : new ClientParticulier();
    }

    private static Panier CreerPanier(PanierViewModel model)
    {
        var panier = new Panier();
        panier.AjouterProduit(ProduitType.SmartphoneHautDeGamme, model.QuantiteSmartphoneHautDeGamme);
        panier.AjouterProduit(ProduitType.SmartphoneMilieuDeGamme, model.QuantiteSmartphoneMilieuDeGamme);
        panier.AjouterProduit(ProduitType.OrdinateurPortable, model.QuantiteOrdinateurPortable);
        return panier;
    }
}
