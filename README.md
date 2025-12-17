# ProductSales

Application ASP.NET Core MVC de calcul de prix pour une entreprise de vente de produits en ligne.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=csharp)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=flat&logo=bootstrap)
![Tests](https://img.shields.io/badge/Tests-21%20passed-success?style=flat)

---

## Apercu

Cette application permet de calculer le prix d'un panier de produits (smartphones et ordinateurs portables) en fonction du type de client :

- **Clients particuliers** : tarifs standards
- **Clients professionnels** : tarifs preferentiels selon le chiffre d'affaires annuel

---

## Fonctionnalites

- Selection du type de client (particulier / professionnel)
- Saisie du chiffre d'affaires pour les professionnels
- Calcul automatique du montant total du panier
- Affichage des prix unitaires appliques
- Grille tarifaire de reference
- Interface responsive avec Bootstrap 5

---

## Grille tarifaire

| Produit | Particulier | Pro < 10M | Pro >= 10M |
|---------|-------------|-----------|------------|
| Smartphone haut de gamme | 1 500 | 1 150 | 1 000 |
| Smartphone milieu de gamme | 800 | 600 | 550 |
| Ordinateur portable | 1 200 | 1 000 | 900 |

---

## Architecture

```
ProductSales/
├── ProductSales.sln
├── ProductSales.Web/                    # Projet ASP.NET Core MVC
│   ├── Controllers/
│   │   └── PanierController.cs          # Controleur principal
│   ├── Models/Domain/
│   │   ├── Client.cs                    # Classe abstraite
│   │   ├── ClientParticulier.cs         # Implementation particulier
│   │   ├── ClientProfessionnel.cs       # Implementation professionnel
│   │   ├── Panier.cs                    # Gestion du panier
│   │   └── ProduitType.cs               # Enum des produits
│   ├── ViewModels/
│   │   └── PanierViewModel.cs           # ViewModel pour la vue
│   └── Views/
│       ├── Panier/Index.cshtml          # Vue principale
│       └── Shared/_Layout.cshtml        # Layout Bootstrap
└── ProductSales.Tests/                  # Tests unitaires xUnit
    ├── ClientParticulierTests.cs
    ├── ClientProfessionnelTests.cs
    └── PanierTests.cs
```

### Choix techniques

| Aspect | Choix | Justification |
|--------|-------|---------------|
| Framework | .NET 8 | Version LTS stable et performante |
| Architecture | MVC | Separation claire des responsabilites |
| UI | Bootstrap 5 | Design moderne et responsive via CDN |
| Tests | xUnit | Framework de test standard pour .NET |
| Domain Model | Classes abstraites + heritage | Polymorphisme pour gerer les types de clients |

### Principes appliques

- **Single Responsibility** : chaque classe a une responsabilite unique
- **Open/Closed** : extensible pour de nouveaux types de clients ou produits
- **Separation des couches** : logique metier dans le domaine, pas dans les controleurs
- **Testabilite** : 100% de la logique metier est testable

---

## Prerequis

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Installation

```bash
# Cloner le repository
git clone https://github.com/VOTRE_USERNAME/ProductSales.git
cd ProductSales

# Restaurer les dependances
dotnet restore
```

---

## Lancer l'application

```bash
dotnet run --project ProductSales.Web
```

L'application sera accessible sur :
- https://localhost:5001
- http://localhost:5000

---

## Lancer les tests

```bash
# Executer tous les tests
dotnet test

# Avec details
dotnet test --verbosity normal
```

### Couverture des tests

| Classe | Tests | Description |
|--------|-------|-------------|
| ClientParticulierTests | 5 | Prix et calcul panier |
| ClientProfessionnelTests | 11 | Prix selon CA, cas limites |
| PanierTests | 5 | Ajout, cumul, validation |

**Total : 21 tests**

---

## Auteur

**Brian Van Bellinghen**

---

## Licence

Ce projet est realise dans le cadre d'un test technique.
