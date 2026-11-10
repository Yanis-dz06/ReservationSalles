
using ReservationSalles.Models;
using ReservationSalles.ViewModels;

namespace ReservationSalles.Views;

public partial class ReservationsPage : ContentPage
{
    private readonly ReservationsViewModel modele = new();

    public ReservationsPage()
    {
        InitializeComponent();
        BindingContext = this.modele;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await this.modele.Charger();
    }

    private async void Ajouter_Clicked(
        object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ReservationPage));
    }

    private async void Modifier_Clicked(
        object sender, EventArgs e)
    {
        Button bouton = (Button)sender;

        Reservation reservation =
            (Reservation)bouton.CommandParameter;

        await Shell.Current.GoToAsync(
            $"{nameof(ReservationPage)}?reservationId={reservation.Id}");
    }
}
