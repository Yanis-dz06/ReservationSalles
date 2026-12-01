
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using ReservationSalles.Models;
using ReservationSalles.Services;

namespace ReservationSalles.ViewModels;

// Statistiques utilisées pour le graphique
public class StatistiqueSalle
{
    public string NomSalle { get; set; } = string.Empty;

    public int NombreReservations { get; set; }

    public double HauteurBarre { get; set; }
}

public class DashboardViewModel : INotifyPropertyChanged
{
    // Nombre total de réservations
    private int nombreReservations;

    public int NombreReservations
    {
        get => nombreReservations;
        set
        {
            nombreReservations = value;
            OnPropertyChanged(nameof(NombreReservations));
        }
    }

    // Réservations en attente
    private int nombreEnAttente;

    public int NombreEnAttente
    {
        get => nombreEnAttente;
        set
        {
            nombreEnAttente = value;
            OnPropertyChanged(nameof(NombreEnAttente));
        }
    }

    // Réservations confirmées
    private int nombreConfirmees;

    public int NombreConfirmees
    {
        get => nombreConfirmees;
        set
        {
            nombreConfirmees = value;
            OnPropertyChanged(nameof(NombreConfirmees));
        }
    }

    // Nombre de salles
    public int NombreSallesDisponibles => 10;

    // Les 5 dernières réservations
    public ObservableCollection<Reservation> ReservationsRecentes
    { get; } = new();

    // Statistiques du graphique
    public ObservableCollection<StatistiqueSalle> StatistiquesSalles
    { get; } = new();

    // Commande Voir les salles
    public Command VoirLesSallesCommand { get; }

    public DashboardViewModel()
    {
        VoirLesSallesCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync(
                nameof(Views.SallesPage));
        });
    }

    // Actualiser toutes les données du tableau de bord
    public async Task Actualiser()
    {
        await BaseReservations.Partage.Initialiser();

        var reservations =
            await BaseReservations.Partage.Lire();

        // 1. Nombre total de réservations
        NombreReservations = reservations.Count;

        // 2. Nombre de réservations en attente
        NombreEnAttente = reservations.Count(
            r => r.Statut == "En attente");

        // 3. Nombre de réservations confirmées
        NombreConfirmees = reservations.Count(
            r => r.Statut == "Confirmée");

        // 4. Réservations récentes
        ReservationsRecentes.Clear();

        var recentes = reservations
            .OrderByDescending(r => r.Id)
            .Take(5)
            .ToList();

        foreach (var reservation in recentes)
        {
            ReservationsRecentes.Add(reservation);
        }

        // 5. Statistiques des réservations par salle
        StatistiquesSalles.Clear();

        string[] salles =
        {
            "Salle 101",
            "Salle 102",
            "Salle 201",
            "Salle 202"
        };

        // Compter les réservations de chaque salle
        int[] nombres = salles
            .Select(salle => reservations.Count(
                r => r.NomSalle == salle))
            .ToArray();

        // Déterminer la valeur maximale
        int maximum = Math.Max(1, nombres.Max());

        // Construire les barres du graphique
        for (int i = 0; i < salles.Length; i++)
        {
            StatistiquesSalles.Add(new StatistiqueSalle
            {
                NomSalle = salles[i],

                NombreReservations = nombres[i],

                HauteurBarre = nombres[i] * 180.0 / maximum
            });
        }
    }

    // Notification des changements
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string nomPropriete)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(nomPropriete));
    }
}
