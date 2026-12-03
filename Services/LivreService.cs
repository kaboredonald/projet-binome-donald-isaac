using BiblioGest.Data;
using BiblioGest.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BiblioGest.Services;

public class LivreService
{
    public List<Livre> GetAll(string recherche = "")
    {
        const string sql = """
            SELECT LivreId, ISBN, Titre, Auteur, CategoryId, Annee,
                   NombreExemplaires, ExemplairesDisponibles
            FROM dbo.Livres
            WHERE ISBN LIKE @Recherche OR Titre LIKE @Recherche OR Auteur LIKE @Recherche
            ORDER BY LivreId DESC;
            """;

        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@Recherche", SqlDbType.NVarChar, 200)
            .Value = $"%{recherche}%";
        connexion.Open();
        using SqlDataReader lecteur = commande.ExecuteReader();
        List<Livre> livres = [];

        while (lecteur.Read())
        {
            livres.Add(LireLivre(lecteur));
        }

        return livres;
    }

    public void Add(Livre livre)
    {
        Valider(livre, requireId: false);
        const string sql = """
            INSERT INTO dbo.Livres
                (ISBN, Titre, Auteur, CategoryId, Annee, NombreExemplaires, ExemplairesDisponibles)
            VALUES
                (@ISBN, @Titre, @Auteur, @CategoryId, @Annee, @NombreExemplaires, @ExemplairesDisponibles);
            """;

        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        AjouterParametres(commande, livre);
        connexion.Open();
        commande.ExecuteNonQuery();
    }

    public void Update(Livre livre)
    {
        Valider(livre, requireId: true);
        const string sql = """
            UPDATE dbo.Livres
            SET ISBN = @ISBN, Titre = @Titre, Auteur = @Auteur,
                CategoryId = @CategoryId, Annee = @Annee,
                NombreExemplaires = @NombreExemplaires,
                ExemplairesDisponibles = @ExemplairesDisponibles
            WHERE LivreId = @LivreId;
            """;

        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        AjouterParametres(commande, livre);
        commande.Parameters.Add("@LivreId", SqlDbType.Int).Value = livre.LivreId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Le livre demandé n'existe pas.");
    }

    public void Delete(int livreId)
    {
        if (livreId <= 0)
            throw new ArgumentOutOfRangeException(nameof(livreId));

        const string sql = "DELETE FROM dbo.Livres WHERE LivreId = @LivreId;";
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@LivreId", SqlDbType.Int).Value = livreId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Le livre demandé n'existe pas.");
    }

    public bool IsbnExists(string isbn, int? livreId = null)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException("L'ISBN est obligatoire.", nameof(isbn));

        const string sql = """
            SELECT COUNT(*)
            FROM dbo.Livres
            WHERE ISBN = @ISBN AND (@LivreId IS NULL OR LivreId <> @LivreId);
            """;

        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@ISBN", SqlDbType.NVarChar, 20).Value = isbn.Trim();
        commande.Parameters.Add("@LivreId", SqlDbType.Int).Value = livreId.HasValue ? livreId.Value : DBNull.Value;
        connexion.Open();
        return Convert.ToInt32(commande.ExecuteScalar()) > 0;
    }

    private static Livre LireLivre(SqlDataReader lecteur) => new()
    {
        LivreId = lecteur.GetInt32(0),
        ISBN = lecteur.GetString(1),
        Titre = lecteur.GetString(2),
        Auteur = lecteur.GetString(3),
        CategoryId = lecteur.GetInt32(4),
        Annee = lecteur.GetInt32(5),
        NombreExemplaires = lecteur.GetInt32(6),
        ExemplairesDisponibles = lecteur.GetInt32(7)
    };

    private static void AjouterParametres(SqlCommand commande, Livre livre)
    {
        commande.Parameters.Add("@ISBN", SqlDbType.NVarChar, 20).Value = livre.ISBN.Trim();
        commande.Parameters.Add("@Titre", SqlDbType.NVarChar, 200).Value = livre.Titre.Trim();
        commande.Parameters.Add("@Auteur", SqlDbType.NVarChar, 150).Value = livre.Auteur.Trim();
        commande.Parameters.Add("@CategoryId", SqlDbType.Int).Value = livre.CategoryId;
        commande.Parameters.Add("@Annee", SqlDbType.Int).Value = livre.Annee;
        commande.Parameters.Add("@NombreExemplaires", SqlDbType.Int).Value = livre.NombreExemplaires;
        commande.Parameters.Add("@ExemplairesDisponibles", SqlDbType.Int).Value = livre.ExemplairesDisponibles;
    }

    private static void Valider(Livre livre, bool requireId)
    {
        ArgumentNullException.ThrowIfNull(livre);
        if (requireId && livre.LivreId <= 0)
            throw new ArgumentOutOfRangeException(nameof(livre), "L'identifiant du livre doit être valide.");
        if (string.IsNullOrWhiteSpace(livre.ISBN) || string.IsNullOrWhiteSpace(livre.Titre) || string.IsNullOrWhiteSpace(livre.Auteur))
            throw new ArgumentException("L'ISBN, le titre et l'auteur sont obligatoires.", nameof(livre));
        if (livre.CategoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(livre), "La catégorie du livre doit être valide.");
        if (livre.NombreExemplaires < 0 || livre.ExemplairesDisponibles < 0 || livre.ExemplairesDisponibles > livre.NombreExemplaires)
            throw new ArgumentException("Le nombre d'exemplaires disponibles doit être compris entre zéro et le total.", nameof(livre));
    }
}
