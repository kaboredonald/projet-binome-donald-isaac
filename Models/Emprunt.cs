namespace BiblioGest.Models;

public class Emprunt
{
    public int EmpruntId { get; set; }
    public int LivreId { get; set; }
    public int AdherentId { get; set; }
    public DateTime DateEmprunt { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourReelle { get; set; }
}
