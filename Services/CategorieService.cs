using BiblioGest.Data;
using BiblioGest.Models;
using Microsoft.Data.SqlClient;

namespace BiblioGest.Services;

public class CategorieService
{
    public List<Categorie> GetAll(string recherche = "")
    {
        const string sql = """
            SELECT CategoryId, NomCategorie
            FROM dbo.Categories
            WHERE NomCategorie LIKE @Recherche
            ORDER BY NomCategorie;
            """;

        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@Recherche", System.Data.SqlDbType.NVarChar, 100)
            .Value = $"%{recherche}%";

        connexion.Open();
        using SqlDataReader lecteur = commande.ExecuteReader();
        List<Categorie> categories = [];

        while (lecteur.Read())
        {
            categories.Add(new Categorie
            {
                CategoryId = lecteur.GetInt32(0),
                NomCategorie = lecteur.GetString(1)
            });
        }

        return categories;
    }

    public void Add(Categorie categorie)
    {
        ArgumentNullException.ThrowIfNull(categorie);
        string nom = categorie.NomCategorie.Trim();
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom de la catégorie est obligatoire.", nameof(categorie));

        const string sql = "INSERT INTO dbo.Categories (NomCategorie) VALUES (@NomCategorie);";
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@NomCategorie", System.Data.SqlDbType.NVarChar, 100).Value = nom;
        connexion.Open();
        commande.ExecuteNonQuery();
    }

    public void Update(Categorie categorie)
    {
        ArgumentNullException.ThrowIfNull(categorie);
        string nom = categorie.NomCategorie.Trim();
        if (categorie.CategoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categorie), "L'identifiant de la catégorie doit être valide.");
        if (string.IsNullOrWhiteSpace(nom))
            throw new ArgumentException("Le nom de la catégorie est obligatoire.", nameof(categorie));

        const string sql = "UPDATE dbo.Categories SET NomCategorie = @NomCategorie WHERE CategoryId = @CategoryId;";
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@NomCategorie", System.Data.SqlDbType.NVarChar, 100).Value = nom;
        commande.Parameters.Add("@CategoryId", System.Data.SqlDbType.Int).Value = categorie.CategoryId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("La catégorie demandée n'existe pas.");
    }

    public void Delete(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId));

        const string sql = "DELETE FROM dbo.Categories WHERE CategoryId = @CategoryId;";
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@CategoryId", System.Data.SqlDbType.Int).Value = categoryId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("La catégorie demandée n'existe pas.");
    }
}
