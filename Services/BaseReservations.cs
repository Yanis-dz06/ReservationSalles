
using ReservationSalles.Models;
using SQLite;

namespace ReservationSalles.Services;

public class BaseReservations
{
    public static BaseReservations Partage { get; } = new();

    private readonly SQLiteAsyncConnection baseDeDonnees;

    private readonly SemaphoreSlim verrouInitialisation = new(1, 1);
    private bool estInitialisee = false;

    public BaseReservations()
    {
        DirectoryInfo? dossier =
            new DirectoryInfo(AppContext.BaseDirectory);

        while (dossier != null &&
               !File.Exists(Path.Combine(
                   dossier.FullName,
                   "ReservationSalles.csproj")))
        {
            dossier = dossier.Parent;
        }

        string chemin = Path.Combine(
            dossier?.FullName ?? AppContext.BaseDirectory,
            "reservations.db3");

        baseDeDonnees = new SQLiteAsyncConnection(
            chemin,
            storeDateTimeAsTicks: false);
    }

    public async Task Initialiser()
    {
        await verrouInitialisation.WaitAsync();

        try
        {
            if (estInitialisee)
                return;

            // Créer la table si elle n'existe pas.
            // Ajouter les colonnes manquantes si nécessaire.
            await baseDeDonnees.CreateTableAsync<Reservation>();

            // Mettre les anciennes réservations sans statut
            // dans la catégorie Confirmée.
            await baseDeDonnees.ExecuteAsync(
                "UPDATE Reservation " +
                "SET Statut = ? " +
                "WHERE Statut IS NULL OR TRIM(Statut) = ''",
                "Confirmée");

            estInitialisee = true;
        }
        finally
        {
            verrouInitialisation.Release();
        }
    }

    // Lire toutes les réservations
    public async Task<List<Reservation>> Lire()
    {
        await Initialiser();

        return await baseDeDonnees
            .Table<Reservation>()
            .ToListAsync();
    }

    // Ajouter une réservation
    public async Task<int> Ajouter(Reservation reservation)
    {
        await Initialiser();

        reservation.Statut = "En attente";

        return await baseDeDonnees.InsertAsync(reservation);
    }

    // Modifier une réservation
    public async Task<int> Modifier(Reservation reservation)
    {
        await Initialiser();

        return await baseDeDonnees.UpdateAsync(reservation);
    }

    // Supprimer une réservation
    public async Task<int> Supprimer(Reservation reservation)
    {
        await Initialiser();

        return await baseDeDonnees.DeleteAsync(reservation);
    }

    // Lire uniquement les réservations en attente
    public async Task<List<Reservation>> LireEnAttente()
    {
        await Initialiser();

        return await baseDeDonnees
            .Table<Reservation>()
            .Where(r => r.Statut == "En attente")
            .ToListAsync();
    }

    // Accepter une réservation
    public async Task<int> Accepter(Reservation reservation)
    {
        await Initialiser();

        reservation.Statut = "Confirmée";

        return await baseDeDonnees.UpdateAsync(reservation);
    }

    // Refuser une réservation
    public async Task<int> Refuser(Reservation reservation)
    {
        await Initialiser();

        reservation.Statut = "Refusée";

        return await baseDeDonnees.UpdateAsync(reservation);
    }
}
