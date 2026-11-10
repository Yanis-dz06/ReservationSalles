
using System.Collections.ObjectModel;
using ReservationSalles.Models;
using ReservationSalles.Services;

namespace ReservationSalles.ViewModels;

public class ReservationsViewModel
{
    public ObservableCollection<Reservation> Reservations { get; } = new();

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

    public async Task Charger()
    {
        await BaseReservations.Partage.Initialiser();

        List<Reservation> lignes =
            await BaseReservations.Partage.Lire();

        Reservations.Clear();

        foreach (Reservation ligne in lignes)
        {
            Reservations.Add(ligne);
        }
    }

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

        if (confirmation == false)
        {
            return;
        }

        await BaseReservations.Partage.Supprimer(reservation);

        await Charger();

        await Shell.Current.DisplayAlert(
            "Suppression",
            "La réservation a été supprimée.",
            "OK");
    }
}
