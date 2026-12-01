
using ReservationSalles.Models;
using ReservationSalles.Services;

namespace ReservationSalles.Views;

public partial class AdminPage : ContentPage
{
    private string statutActuel = "En attente";

    public AdminPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ChargerReservations();
    }

    private async Task ChargerReservations()
    {
        var toutesReservations =
            await BaseReservations.Partage.Lire();

        ListeReservations.ItemsSource =
            toutesReservations
                .Where(r => r.Statut == statutActuel)
                .OrderBy(r => r.Date)
                .ToList();
    }

    private async Task ChangerOnglet(string statut)
    {
        statutActuel = statut;

        BoutonAttente.BackgroundColor =
            Color.FromArgb(
                statut == "En attente" ? "#D97706" : "#64748B");

        BoutonConfirmees.BackgroundColor =
            Color.FromArgb(
                statut == "Confirmée" ? "#16A34A" : "#64748B");

        BoutonRefusees.BackgroundColor =
            Color.FromArgb(
                statut == "Refusée" ? "#DC2626" : "#64748B");

        await ChargerReservations();
    }

    private async void Attente_Clicked(
        object sender,
        EventArgs e)
    {
        await ChangerOnglet("En attente");
    }

    private async void Confirmees_Clicked(
        object sender,
        EventArgs e)
    {
        await ChangerOnglet("Confirmée");
    }

    private async void Refusees_Clicked(
        object sender,
        EventArgs e)
    {
        await ChangerOnglet("Refusée");
    }

    private async void Accepter_Clicked(
        object sender,
        EventArgs e)
    {
        if (sender is Button bouton &&
            bouton.CommandParameter is Reservation reservation)
        {
            bool confirmation = await DisplayAlert(
                "Confirmation",
                "Accepter cette réservation ?",
                "Oui",
                "Non");

            if (!confirmation)
                return;

            await BaseReservations.Partage.Accepter(reservation);

            await ChargerReservations();
        }
    }

    private async void Refuser_Clicked(
        object sender,
        EventArgs e)
    {
        if (sender is Button bouton &&
            bouton.CommandParameter is Reservation reservation)
        {
            bool confirmation = await DisplayAlert(
                "Confirmation",
                "Refuser cette réservation ?",
                "Oui",
                "Non");

            if (!confirmation)
                return;

            await BaseReservations.Partage.Refuser(reservation);

            await ChargerReservations();
        }
    }

    private async void Deconnexion_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
