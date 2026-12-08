namespace BiblioGest.Models;

public class Emprunt
{
    public int EmpruntId { get; set; }
    public int LivreId { get; set; }
    public int AdherentId { get; set; }
    public DateTime DateEmprunt { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourReelle { get; set; }
    public string ISBN { get; set; } = string.Empty;
    public string TitreLivre { get; set; } = string.Empty;
    public string MatriculeAdherent { get; set; } = string.Empty;
    public string NomAdherent { get; set; } = string.Empty;
    public bool EnRetard => DateRetourReelle is null && DateRetourPrevue.Date < DateTime.Today;
}
