
using ReservationSalles.ViewModels;

namespace ReservationSalles.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage()
    {
        InitializeComponent();

        _viewModel = new DashboardViewModel();
        BindingContext = _viewModel;
    }

    // Actualiser les statistiques
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.Actualiser();
    }

    // Ouvrir la connexion administrateur
    private async void Administration_Clicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            "//Administration/AdminLoginPage");
    }

    // Afficher l'aide
    private async void Aide_Clicked(
        object sender,
        EventArgs e)
    {
        await DisplayAlert(
            "Besoin d'aide ?",
            "Comment utiliser ReservationSalles ?\n\n" +
            "1. Cliquez sur Voir les salles pour consulter les salles.\n\n" +
            "2. Sélectionnez une salle et choisissez une date et un horaire.\n\n" +
            "3. Enregistrez votre réservation.\n\n" +
            "4. Votre demande sera placée en attente.\n\n" +
            "5. L'administrateur pourra accepter ou refuser votre demande.\n\n" +
            "6. Consultez Mes réservations pour retrouver vos demandes.",
            "Fermer");
    }

    // Ouvrir la page Mes réservations
    private async void MesReservations_Clicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            "//Reservations/ReservationsPage");
    }
}
