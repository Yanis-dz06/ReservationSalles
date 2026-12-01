
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using ReservationSalles.Models;
using ReservationSalles.Services;

namespace ReservationSalles.ViewModels;

public class ReservationsViewModel : INotifyPropertyChanged
{
    // Liste affichée dans l'application
    public ObservableCollection<Reservation> Reservations { get; } = new();

    // Liste complète des réservations SQLite
    private List<Reservation> _toutesLesReservations = new();

    private string _texteRecherche = "";

    public event PropertyChangedEventHandler? PropertyChanged;

    public string TexteRecherche
    {
        get => _texteRecherche;
        set
        {
            if (_texteRecherche != value)
            {
                _texteRecherche = value ?? "";

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(TexteRecherche)));

                FiltrerReservations();
            }
        }
    }

    public Command AjouterCommand { get; }

    public Command<Reservation> SupprimerCommand { get; }

    public ReservationsViewModel()
    {
        AjouterCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync(
                nameof(Views.ReservationPage));
        });

        SupprimerCommand = new Command<Reservation>(
            async (reservation) => await Supprimer(reservation));
    }

    // Charger les réservations depuis SQLite
    public async Task Charger()
    {
        await BaseReservations.Partage.Initialiser();

        _toutesLesReservations =
            await BaseReservations.Partage.Lire();

        // Appliquer la recherche actuelle
        FiltrerReservations();
    }

    // Filtrer les réservations
    private void FiltrerReservations()
    {
        string recherche = (_texteRecherche ?? "")
            .Trim()
            .ToLowerInvariant();

        var resultats = _toutesLesReservations.Where(r =>
            string.IsNullOrEmpty(recherche) ||

            (r.NomUtilisateur ?? "")
                .ToLowerInvariant()
                .Contains(recherche) ||

            (r.NomSalle ?? "")
                .ToLowerInvariant()
                .Contains(recherche) ||

            r.Date.ToString("dd/MM/yyyy")
                .Contains(recherche) ||

            (r.PlageHoraire ?? "")
                .ToLowerInvariant()
                .Contains(recherche)
        ).ToList();

        Reservations.Clear();

        foreach (Reservation reservation in resultats)
        {
            Reservations.Add(reservation);
        }
    }

    // Supprimer une réservation
    public async Task Supprimer(Reservation reservation)
    {
        if (reservation == null)
        {
            return;
        }

        bool confirmation = await Shell.Current.DisplayAlert(
            "Confirmation",
            "Voulez-vous vraiment supprimer cette réservation ?",
            "Oui",
            "Non");

        if (!confirmation)
        {
            return;
        }

        await BaseReservations.Partage.Supprimer(reservation);

        // Recharger les données après suppression
        await Charger();

        await Shell.Current.DisplayAlert(
            "Suppression",
            "La réservation a été supprimée.",
            "OK");
    }
}
