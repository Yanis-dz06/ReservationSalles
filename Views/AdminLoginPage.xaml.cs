
using ReservationSalles.Services;

namespace ReservationSalles.Views;

public partial class AdminLoginPage : ContentPage
{
    public AdminLoginPage()
    {
        InitializeComponent();
    }

    private async void Connexion_Clicked(
        object sender,
        EventArgs e)
    {
        ErreurLabel.IsVisible = false;

        string email = EmailEntry.Text?.Trim() ?? "";
        string motDePasse = MotDePasseEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(motDePasse))
        {
            ErreurLabel.Text =
                "Veuillez remplir tous les champs.";

            ErreurLabel.IsVisible = true;
            return;
        }

        bool connexionValide =
            AdminAuthService.VerifierConnexion(
                email,
                motDePasse);

        if (!connexionValide)
        {
            ErreurLabel.Text =
                "Adresse e-mail ou mot de passe incorrect.";

            ErreurLabel.IsVisible = true;
            return;
        }

        // Effacer le mot de passe du formulaire
        MotDePasseEntry.Text = "";

        // Ouvrir la page Administration
        await Navigation.PushModalAsync(
            new NavigationPage(new AdminPage()));
    }
}
