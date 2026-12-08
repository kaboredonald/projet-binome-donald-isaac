namespace BiblioGest.Models;

public class Adherent
{
    public int AdherentId { get; set; }
    public string Matricule { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; } = DateTime.Today;
    public bool EstActif { get; set; } = true;
    public string NomComplet => $"{Prenom} {Nom}";
}
