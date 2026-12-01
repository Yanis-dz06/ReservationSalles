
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

public class ReservationViewModel : INotifyPropertyChanged
{
    private string _nomUtilisateur = "";
    private string _salleSelectionnee = "";
    private DateTime _dateReservation = DateTime.Today;
    private string _horaireSelectionne = "";
    private int _reservationId = 0;
    private int _versionChargement = 0;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string NomUtilisateur
    {
        get => _nomUtilisateur;
        set
        {
            _nomUtilisateur = value;
            Notifier(nameof(NomUtilisateur));
        }
    }

    public List<string> Salles { get; } = new()
    {
        "Salle 101",
        "Salle 102",
        "Salle 201",
        "Salle 202"
    };

    public string SalleSelectionnee
    {
        get => _salleSelectionnee;
        set
        {
            _salleSelectionnee = value;
            Notifier(nameof(SalleSelectionnee));
            _ = ActualiserHoraires();
        }
    }

    public DateTime DateReservation
    {
        get => _dateReservation;
        set
        {
            _dateReservation = value;
            Notifier(nameof(DateReservation));
            _ = ActualiserHoraires();
        }
    }

    private readonly List<string> _tousLesHoraires = new()
    {
        "08:00 - 10:00",
        "10:00 - 12:00",
        "12:00 - 14:00",
        "14:00 - 16:00",
        "16:00 - 18:00"
    };

    public ObservableCollection<string> Horaires { get; } = new();

    public string HoraireSelectionne
    {
        get => _horaireSelectionne;
        set
        {
            _horaireSelectionne = value;
            Notifier(nameof(HoraireSelectionne));
        }
    }

    public string TexteBouton =>
        _reservationId == 0
            ? "Réserver"
            : "Enregistrer les modifications";

    public Command ReserverCommand { get; }

    public ReservationViewModel()
    {
        ReserverCommand = new Command(async () =>
        {
            await Reserver();
        });

        foreach (string horaire in _tousLesHoraires)
        {
            Horaires.Add(horaire);
        }
    }

    private void Notifier(string propriete)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propriete));
    }

    public async Task ActualiserHoraires()
    {
        int version = ++_versionChargement;

        if (string.IsNullOrWhiteSpace(SalleSelectionnee))
        {
            return;
        }

        try
        {
            await BaseReservations.Partage.Initialiser();

            List<Reservation> reservations =
                await BaseReservations.Partage.Lire();

            if (version != _versionChargement)
                return;

            List<string> horairesDisponibles =
                _tousLesHoraires
                    .Where(h => !reservations.Any(r =>
                        r.Id != _reservationId &&
                        r.NomSalle == SalleSelectionnee &&
                        r.Date.Date == DateReservation.Date &&
                        r.PlageHoraire == h))
                    .ToList();

            Horaires.Clear();

            foreach (string horaire in horairesDisponibles)
            {
                Horaires.Add(horaire);
            }

            if (!horairesDisponibles.Contains(HoraireSelectionne))
            {
                HoraireSelectionne = "";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Erreur de chargement des horaires : {ex.Message}");
        }
    }

    public void ChargerReservation(Reservation reservation)
    {
        _reservationId = reservation.Id;

        NomUtilisateur = reservation.NomUtilisateur;
        SalleSelectionnee = reservation.NomSalle;
        DateReservation = reservation.Date;
        HoraireSelectionne = reservation.PlageHoraire;

        Notifier(nameof(TexteBouton));

        _ = ActualiserHoraires();
    }

    private async Task Reserver()
    {
        if (string.IsNullOrWhiteSpace(NomUtilisateur))
        {
            await Shell.Current.DisplayAlert(
                "Information manquante",
                "Veuillez entrer votre nom.",
                "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(SalleSelectionnee))
        {
            await Shell.Current.DisplayAlert(
                "Information manquante",
                "Veuillez choisir une salle.",
                "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(HoraireSelectionne))
        {
            await Shell.Current.DisplayAlert(
                "Information manquante",
                "Veuillez choisir une plage horaire.",
                "OK");
            return;
        }

        await BaseReservations.Partage.Initialiser();

        List<Reservation> reservations =
            await BaseReservations.Partage.Lire();

        foreach (Reservation reservation in reservations)
        {
            if (reservation.Id != _reservationId &&
                reservation.NomSalle == SalleSelectionnee &&
                reservation.Date.Date == DateReservation.Date &&
                reservation.PlageHoraire == HoraireSelectionne)
            {
                await Shell.Current.DisplayAlert(
                    "Salle indisponible",
                    $"La {SalleSelectionnee} est déjà réservée le {DateReservation:dd/MM/yyyy} de {HoraireSelectionne}.",
                    "OK");

                await ActualiserHoraires();
                return;
            }
        }

        Reservation reservationEnregistree = new Reservation
        {
            Id = _reservationId,
            NomUtilisateur = NomUtilisateur.Trim(),
            NomSalle = SalleSelectionnee,
            Date = DateReservation,
            PlageHoraire = HoraireSelectionne
        };

        if (_reservationId == 0)
        {
            await BaseReservations.Partage.Ajouter(
                reservationEnregistree);

            await Shell.Current.DisplayAlert(
                "Réservation confirmée",
                "La réservation a été enregistrée.",
                "OK");
        }
        else
        {
            await BaseReservations.Partage.Modifier(
                reservationEnregistree);

            await Shell.Current.DisplayAlert(
                "Modification confirmée",
                "La réservation a été modifiée.",
                "OK");
        }

        await Shell.Current.GoToAsync("..");
    }
}
