
using ReservationSalles.Models;
using SQLite;

namespace ReservationSalles.Services;

public class BaseReservations
{
    public static BaseReservations Partage { get; } = new();

    private readonly SQLiteAsyncConnection baseDeDonnees;

    public BaseReservations()
    {
        DirectoryInfo? dossier = new DirectoryInfo(AppContext.BaseDirectory);

        while (dossier != null &&
               !File.Exists(Path.Combine(dossier.FullName, "ReservationSalles.csproj")))
        {
            dossier = dossier.Parent;
        }

        string chemin = Path.Combine(
            dossier?.FullName ?? AppContext.BaseDirectory,
            "reservations.db3");

        this.baseDeDonnees = new SQLiteAsyncConnection(
            chemin,
            storeDateTimeAsTicks: false);
    }

    public async Task Initialiser()
    {
        await this.baseDeDonnees.CreateTableAsync<Reservation>();
    }

    public Task<List<Reservation>> Lire()
    {
        return this.baseDeDonnees.Table<Reservation>().ToListAsync();
    }

    public Task<int> Ajouter(Reservation reservation)
    {
        return this.baseDeDonnees.InsertAsync(reservation);
    }

    public Task<int> Modifier(Reservation reservation)
    {
        return this.baseDeDonnees.UpdateAsync(reservation);
    }

    public Task<int> Supprimer(Reservation reservation)
    {
        return this.baseDeDonnees.DeleteAsync(reservation);
    }
}
