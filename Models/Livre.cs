namespace BiblioGest.Models;

public class Livre
{
    public int LivreId { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string Auteur { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int Annee { get; set; }
    public int NombreExemplaires { get; set; }
    public int ExemplairesDisponibles { get; set; }
}
