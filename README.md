# ReservationSalles

Application **.NET MAUI** permettant de consulter les salles disponibles et de gérer les réservations à l'aide d'une base de données **SQLite**.

## Présentation du projet

**ReservationSalles** est une application développée avec **.NET MAUI, C#, XAML, SQLite et Visual Studio 2022**, dans le cadre du cours de programmation.

L'application permet de :

- consulter les salles disponibles ;
- afficher les informations détaillées d'une salle ;
- effectuer une réservation ;
- vérifier la disponibilité d'une salle ;
- consulter les réservations effectuées ;
- modifier une réservation existante ;
- supprimer une réservation ;
- sauvegarder les réservations dans une base de données SQLite.

Les salles utilisées dans le projet sont des données de démonstration.

Les réservations sont enregistrées dans une base de données **SQLite** et restent disponibles après la fermeture et le redémarrage de l'application.

## Fonctionnalités

### Tableau de bord

Le tableau de bord permet de :

- afficher le nombre de salles disponibles ;
- afficher le nombre de réservations enregistrées ;
- accéder à la liste des salles.

Les informations relatives aux réservations sont actualisées à partir des données enregistrées.

### Liste des salles

La liste affiche les informations principales de chaque salle :

- nom de la salle ;
- capacité ;
- localisation ;
- disponibilité ;
- équipements ;
- bouton permettant de consulter les détails.

Les salles utilisées dans l'application sont :

- Salle 101
- Salle 102
- Salle 201
- Salle 202

### Détail d'une salle

La page de détail permet de consulter :

- le nom de la salle ;
- la capacité ;
- la localisation ;
- la disponibilité ;
- les équipements disponibles.

Un bouton **Réserver** permet d'accéder au formulaire de réservation.

### Réservation

Le formulaire de réservation permet de saisir :

- le nom de l'utilisateur ;
- la salle ;
- la date ;
- la plage horaire.

Lorsque l'utilisateur accède au formulaire depuis la page de détail, la salle sélectionnée est transmise à la page de réservation.

Après validation, la réservation est enregistrée dans la base de données SQLite.

### Validation

Le formulaire vérifie les informations nécessaires avant de confirmer une réservation.

Les informations vérifiées sont :

- le nom de l'utilisateur ;
- la salle sélectionnée ;
- la plage horaire.

Une alerte est affichée lorsqu'une information obligatoire est manquante.

Après une saisie valide, une confirmation affiche :

- le nom de l'utilisateur ;
- la salle ;
- la date ;
- la plage horaire.

### Vérification des disponibilités

L'application vérifie si une salle possède déjà une réservation pour la même date et la même plage horaire.

Une même salle ne peut donc pas être réservée deux fois au même moment.

Si la salle est déjà réservée, un message **Salle indisponible** est affiché et la nouvelle réservation n'est pas ajoutée.

Cette vérification permet d'éviter les doublons.

### Mes réservations

La page **Mes réservations** permet de consulter les réservations enregistrées dans SQLite.

Pour chaque réservation, l'application affiche :

- le nom de la salle ;
- le nom de l'utilisateur ;
- la date ;
- la plage horaire.

La page est accessible depuis le menu de navigation.

Elle permet également de gérer les réservations existantes.

### Ajout d'une réservation

L'utilisateur peut ajouter une nouvelle réservation en remplissant le formulaire.

Les étapes sont :

1. Ouvrir le formulaire de réservation.
2. Entrer le nom de l'utilisateur.
3. Sélectionner une salle.
4. Choisir une date.
5. Choisir une plage horaire.
6. Cliquer sur **Réserver**.

Après validation, la réservation est enregistrée dans SQLite et apparaît dans la liste **Mes réservations**.

### Modification d'une réservation

L'application permet de modifier une réservation existante.

L'utilisateur peut :

1. Ouvrir **Mes réservations**.
2. Sélectionner la réservation à modifier.
3. Cliquer sur **Modifier**.
4. Modifier les informations nécessaires.
5. Enregistrer les modifications.

Les nouvelles informations remplacent les anciennes dans la base de données SQLite.

L'application vérifie également les conflits de réservation avant d'enregistrer les modifications.

### Suppression d'une réservation

L'application permet de supprimer une réservation enregistrée.

L'utilisateur peut :

1. Ouvrir **Mes réservations**.
2. Choisir la réservation à supprimer.
3. Cliquer sur **Supprimer**.
4. Confirmer la suppression, si une confirmation est demandée.

La réservation est supprimée de la base de données SQLite et disparaît de la liste.

### Sauvegarde permanente

Contrairement à la première version du projet, les réservations ne sont plus conservées uniquement en mémoire.

Elles sont enregistrées dans le fichier :

`reservations.db3`

Cela permet de :

- conserver les réservations après la fermeture de l'application ;
- retrouver les réservations au prochain démarrage ;
- enregistrer les modifications ;
- supprimer définitivement les réservations choisies ;
- consulter les données enregistrées avec DB Browser for SQLite.

## Architecture MVVM

L'application utilise l'architecture **MVVM (Model-View-ViewModel)** selon les notions étudiées dans le cours.

Cette architecture permet de séparer les données, l'interface et la logique de présentation.

### Models

Le dossier `Models` contient les classes représentant les données de l'application :

- `Salle.cs` : représente une salle.
- `Reservation.cs` : représente une réservation et contient les informations nécessaires à son enregistrement dans SQLite.

Le modèle `Reservation` contient notamment :

- `Id` : identifiant de la réservation ;
- `NomUtilisateur` : nom de l'utilisateur ;
- `NomSalle` : salle réservée ;
- `Date` : date de réservation ;
- `PlageHoraire` : horaire choisi.

### Services

Le dossier `Services` contient :

- `BaseReservations.cs` : gère l'accès à la base de données SQLite et les opérations sur les réservations.

Cette classe utilise `SQLiteAsyncConnection` pour communiquer avec la base de données.

Elle remplace l'ancien service de gestion temporaire des réservations.

### Views

Le dossier `Views` contient les interfaces de l'application réalisées avec XAML :

- `DashboardPage` : tableau de bord.
- `SallesPage` : liste des salles.
- `SalleDetailPage` : détails d'une salle.
- `ReservationPage` : formulaire d'ajout et de modification d'une réservation.
- `ReservationsPage` : liste des réservations avec les actions de gestion.

### ViewModels

Le dossier `ViewModels` contient la logique de présentation :

- `DashboardViewModel.cs`
- `SallesViewModel.cs`
- `SalleDetailViewModel.cs`
- `ReservationViewModel.cs`
- `ReservationsViewModel.cs`

Les ViewModels permettent de gérer les données affichées, les interactions avec l'utilisateur et la communication avec le service de réservation.

### Binding

Les propriétés des ViewModels sont reliées aux éléments de l'interface avec les `Binding`.

Par exemple :

```xml
<CollectionView ItemsSource="{Binding Reservations}"
                SelectionMode="None">
</CollectionView>
```

Le `BindingContext` permet de connecter une View à son ViewModel.

Exemple :

```csharp
BindingContext = new ReservationViewModel();
```

### Command

Les actions des boutons peuvent être gérées avec des `Command` dans les ViewModels.

Par exemple :

```xml
<Button
    Text="Réserver"
    Command="{Binding ReserverCommand}" />
```

Cette organisation permet de séparer la logique de présentation du code de l'interface.

## Base de données SQLite

### Présentation

L'application utilise **SQLite** pour stocker les réservations localement.

SQLite est une base de données relationnelle légère qui fonctionne sans serveur externe.

Les données sont enregistrées dans un fichier :

`reservations.db3`

### Connexion à SQLite

La connexion à la base de données est gérée par la classe :

`Services/BaseReservations.cs`

Cette classe utilise :

```csharp
SQLiteAsyncConnection
```

Elle permet d'effectuer des opérations asynchrones sur la base de données.

### Table Reservation

La table `Reservation` contient les colonnes suivantes :

| Colonne | Description |
|---|---|
| Id | Identifiant unique |
| NomUtilisateur | Nom de l'utilisateur |
| NomSalle | Salle réservée |
| Date | Date de réservation |
| PlageHoraire | Horaire de réservation |

### Opérations CRUD

L'application utilise les quatre opérations principales de gestion des données :

| Opération | Description |
|---|---|
| Create | Ajouter une réservation |
| Read | Consulter les réservations |
| Update | Modifier une réservation |
| Delete | Supprimer une réservation |

Ces opérations permettent de gérer les réservations enregistrées dans SQLite.

### Vérification avec DB Browser for SQLite

Le logiciel **DB Browser for SQLite** permet de consulter directement le contenu du fichier `reservations.db3`.

Il permet notamment de :

1. Ouvrir la base de données.
2. Sélectionner la table `Reservation`.
3. Consulter les réservations enregistrées.
4. Vérifier les données après un ajout.
5. Vérifier les données après une modification.
6. Vérifier qu'une réservation supprimée n'existe plus dans la table.

Les tests réalisés ont permis de vérifier l'enregistrement et la suppression des réservations.

## Navigation

La navigation de l'application utilise **AppShell** et les routes .NET MAUI.

Le parcours principal est :

```text
Tableau de bord
       |
       v
Liste des salles
       |
       v
Détail d'une salle
       |
       v
Réserver
       |
       v
Formulaire de réservation
       |
       v
Validation
       |
       v
Enregistrement SQLite
       |
       v
Mes réservations
       |
       +--> Ajouter
       |
       +--> Modifier
       |
       +--> Supprimer
```

Les principales pages sont :

- `DashboardPage`
- `SallesPage`
- `SalleDetailPage`
- `ReservationPage`
- `ReservationsPage`

La salle sélectionnée est transmise de `SalleDetailPage` vers `ReservationPage`.

## Structure du projet

```text
ReservationSalles
|
|-- Images
|
|-- Models
|   |-- Salle.cs
|   |-- Reservation.cs
|
|-- Services
|   |-- BaseReservations.cs
|
|-- ViewModels
|   |-- DashboardViewModel.cs
|   |-- SallesViewModel.cs
|   |-- SalleDetailViewModel.cs
|   |-- ReservationViewModel.cs
|   |-- ReservationsViewModel.cs
|
|-- Views
|   |-- DashboardPage.xaml
|   |-- DashboardPage.xaml.cs
|   |-- SallesPage.xaml
|   |-- SallesPage.xaml.cs
|   |-- SalleDetailPage.xaml
|   |-- SalleDetailPage.xaml.cs
|   |-- ReservationPage.xaml
|   |-- ReservationPage.xaml.cs
|   |-- ReservationsPage.xaml
|   |-- ReservationsPage.xaml.cs
|
|-- Platforms
|
|-- Resources
|   |-- Styles
|
|-- App.xaml
|-- App.xaml.cs
|-- AppShell.xaml
|-- AppShell.xaml.cs
|-- MainPage.xaml
|-- MauiProgram.cs
|-- ReservationSalles.csproj
|-- README.md
```

Le fichier `reservations.db3` est utilisé pour le stockage local des données et n'a pas besoin d'être envoyé sur GitHub.

## Technologies utilisées

- C#
- .NET MAUI
- XAML
- SQLite
- SQLiteAsyncConnection
- Architecture MVVM
- Visual Studio 2022
- DB Browser for SQLite
- Git
- GitHub

## Gestion des réservations

La gestion des réservations repose sur la classe `BaseReservations`.

Les informations sont enregistrées dans SQLite.

L'application permet :

- l'ajout d'une réservation ;
- la consultation des réservations ;
- la modification d'une réservation ;
- la suppression d'une réservation ;
- la vérification des conflits de réservation ;
- la conservation des données après la fermeture de l'application.

Les informations affichées dans **Mes réservations** sont récupérées depuis la base de données.

## Données

Les salles utilisées dans l'application sont des données de démonstration :

- Salle 101
- Salle 102
- Salle 201
- Salle 202

Les réservations sont créées par les utilisateurs et enregistrées dans SQLite.

Les données restent disponibles après le redémarrage de l'application.

## Captures d'écran

### Tableau de bord

![Tableau de bord](Images/dashboard.png)

### Liste des salles

![Liste des salles](Images/salles.png)

### Détail d'une salle

![Détail d'une salle](Images/salle-detail.png)

### Formulaire de réservation

![Formulaire de réservation](Images/reservation.png)

### Confirmation de réservation

![Confirmation de réservation](Images/reservation-confirmation.png)

### Mes réservations

![Mes réservations](Images/reservations.png)

Les captures doivent correspondre à la version actuelle de l'application.

## Guide d'exécution

1. Ouvrir le projet `ReservationSalles` dans Visual Studio 2022.
2. Vérifier que .NET MAUI est installé.
3. Restaurer les packages NuGet nécessaires, notamment celui utilisé pour SQLite.
4. Ouvrir la solution du projet.
5. Sélectionner **Windows Machine** comme cible d'exécution.
6. Appuyer sur **F5** pour lancer l'application.
7. Le tableau de bord s'affiche au démarrage.
8. Cliquer sur **Voir les salles**.
9. Sélectionner une salle et cliquer sur **Voir**.
10. Consulter les détails de la salle.
11. Cliquer sur **Réserver**.
12. Entrer le nom de l'utilisateur.
13. Choisir une salle.
14. Choisir une date.
15. Choisir une plage horaire.
16. Cliquer sur **Réserver**.
17. Une confirmation de réservation s'affiche.
18. Ouvrir le menu de navigation.
19. Cliquer sur **Mes réservations**.
20. Vérifier que la réservation apparaît dans la liste.
21. Utiliser **Modifier** pour changer une réservation.
22. Utiliser **Supprimer** pour retirer une réservation.
23. Fermer et redémarrer l'application.
24. Vérifier que les réservations non supprimées sont toujours disponibles.

## Tests réalisés

Les fonctionnalités suivantes ont été testées pendant le développement :

- affichage des réservations ;
- ajout d'une nouvelle réservation ;
- enregistrement des informations dans SQLite ;
- consultation des données avec DB Browser for SQLite ;
- suppression d'une réservation ;
- vérification de la disparition de la réservation supprimée ;
- conservation des données dans la base SQLite.

## Gestion des versions avec Git et GitHub

Le projet utilise **Git** pour suivre les modifications du code source.

Le dépôt GitHub permet de conserver les différentes versions du projet.

Les modifications apportées comprennent :

- l'intégration de SQLite ;
- l'ajout de `BaseReservations.cs` ;
- la modification du modèle `Reservation.cs` ;
- l'adaptation des ViewModels ;
- la modification des pages de réservation ;
- l'ajout de la gestion des réservations enregistrées ;
- la suppression de l'ancien service temporaire `ReservationService.cs`.

Le fichier de base de données contenant les réservations locales est conservé séparément du code source envoyé sur GitHub.

## Projet

Projet réalisé dans le cadre du cours de programmation avec **.NET MAUI, C#, XAML, SQLite et l'architecture MVVM**.

Cette version du projet intègre la persistance des données et les opérations CRUD nécessaires à la gestion des réservations.