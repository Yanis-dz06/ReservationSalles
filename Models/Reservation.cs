
using SQLite;

namespace ReservationSalles.Models;

public class Reservation
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string NomUtilisateur { get; set; } = string.Empty;

    public string NomSalle { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public string PlageHoraire { get; set; } = string.Empty;

    // Statut de validation par l'administrateur
    public string Statut { get; set; } = "En attente";
}
