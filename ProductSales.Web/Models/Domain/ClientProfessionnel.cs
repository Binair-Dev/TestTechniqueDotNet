namespace ProductSales.Web.Models.Domain;

public class ClientProfessionnel : Client
{
    private const decimal SeuilCaAnnuel = 10_000_000m;

    public decimal ChiffreAffairesAnnuel { get; }

    public ClientProfessionnel(decimal chiffreAffairesAnnuel)
    {
        ChiffreAffairesAnnuel = chiffreAffairesAnnuel;
    }

    private static readonly Dictionary<ProduitType, decimal> _prixGrandCompte = new()
    {
        { ProduitType.SmartphoneHautDeGamme, 1000m },
        { ProduitType.SmartphoneMilieuDeGamme, 550m },
        { ProduitType.OrdinateurPortable, 900m }
    };

    private static readonly Dictionary<ProduitType, decimal> _prixPetitCompte = new()
    {
        { ProduitType.SmartphoneHautDeGamme, 1150m },
        { ProduitType.SmartphoneMilieuDeGamme, 600m },
        { ProduitType.OrdinateurPortable, 1000m }
    };

    public override decimal GetPrix(ProduitType produit)
    {
        return ChiffreAffairesAnnuel >= SeuilCaAnnuel
            ? _prixGrandCompte[produit]
            : _prixPetitCompte[produit];
    }
}
