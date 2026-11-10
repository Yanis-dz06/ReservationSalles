
using System.ComponentModel;
using ReservationSalles.Services;

namespace ReservationSalles.ViewModels;

public class DashboardViewModel : INotifyPropertyChanged
{
    private int nombreReservations;

    public int NombreReservations
    {
        get => nombreReservations;
        set
        {
            nombreReservations = value;
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nameof(NombreReservations)));
        }
    }

    public int NombreSallesDisponibles => 10;

    public Command VoirLesSallesCommand { get; }

    public DashboardViewModel()
    {
        VoirLesSallesCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync(nameof(Views.SallesPage));
        });
    }

    public async Task Actualiser()
    {
        await BaseReservations.Partage.Initialiser();

        var reservations = await BaseReservations.Partage.Lire();

        NombreReservations = reservations.Count;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
