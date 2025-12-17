namespace ProductSales.Web.Models.Domain;

public class ClientParticulier : Client
{
    private static readonly Dictionary<ProduitType, decimal> _prix = new()
    {
        { ProduitType.SmartphoneHautDeGamme, 1500m },
        { ProduitType.SmartphoneMilieuDeGamme, 800m },
        { ProduitType.OrdinateurPortable, 1200m }
    };

    public override decimal GetPrix(ProduitType produit)
    {
        return _prix[produit];
    }
}
