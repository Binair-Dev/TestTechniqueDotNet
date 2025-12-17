using System.ComponentModel.DataAnnotations;

namespace ProductSales.Web.ViewModels;

public class PanierViewModel
{
    [Display(Name = "Type de client")]
    [Required(ErrorMessage = "Veuillez sélectionner un type de client")]
    public string TypeClient { get; set; } = "Particulier";

    [Display(Name = "Chiffre d'affaires annuel (€)")]
    [Range(0, double.MaxValue, ErrorMessage = "Le CA doit être positif")]
    public decimal? ChiffreAffairesAnnuel { get; set; }

    [Display(Name = "Smartphone haut de gamme")]
    [Range(0, int.MaxValue, ErrorMessage = "La quantité doit être positive")]
    public int QuantiteSmartphoneHautDeGamme { get; set; }

    [Display(Name = "Smartphone milieu de gamme")]
    [Range(0, int.MaxValue, ErrorMessage = "La quantité doit être positive")]
    public int QuantiteSmartphoneMilieuDeGamme { get; set; }

    [Display(Name = "Ordinateur portable")]
    [Range(0, int.MaxValue, ErrorMessage = "La quantité doit être positive")]
    public int QuantiteOrdinateurPortable { get; set; }

    public decimal? MontantTotal { get; set; }

    public Dictionary<string, decimal>? DetailsPrix { get; set; }
}
