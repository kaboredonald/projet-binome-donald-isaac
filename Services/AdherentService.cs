using BiblioGest.Data;
using BiblioGest.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BiblioGest.Services;

public class AdherentService
{
    public List<Adherent> GetAll(string recherche = "")
    {
        const string sql = """
            SELECT AdherentId, Nom, Prenom, Email, Telephone, Adresse, DateInscription
            FROM dbo.Adherents
            WHERE Nom LIKE @Recherche OR Prenom LIKE @Recherche OR Email LIKE @Recherche
            ORDER BY Nom, Prenom;
            """;

        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@Recherche", SqlDbType.NVarChar, 200).Value = $"%{recherche}%";
        connexion.Open();
        using SqlDataReader lecteur = commande.ExecuteReader();
        List<Adherent> adherents = [];

        while (lecteur.Read())
        {
            adherents.Add(new Adherent
            {
                AdherentId = lecteur.GetInt32(0),
                Nom = lecteur.GetString(1),
                Prenom = lecteur.GetString(2),
                Email = lecteur.IsDBNull(3) ? string.Empty : lecteur.GetString(3),
                Telephone = lecteur.IsDBNull(4) ? string.Empty : lecteur.GetString(4),
                Adresse = lecteur.IsDBNull(5) ? string.Empty : lecteur.GetString(5),
                DateInscription = lecteur.GetDateTime(6)
            });
        }

        return adherents;
    }

    public void Add(Adherent adherent)
    {
        Valider(adherent, requireId: false);
        const string sql = """
            INSERT INTO dbo.Adherents (Nom, Prenom, Email, Telephone, Adresse, DateInscription)
            VALUES (@Nom, @Prenom, @Email, @Telephone, @Adresse, @DateInscription);
            """;
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        AjouterParametres(commande, adherent);
        connexion.Open();
        commande.ExecuteNonQuery();
    }

    public void Update(Adherent adherent)
    {
        Valider(adherent, requireId: true);
        const string sql = """
            UPDATE dbo.Adherents
            SET Nom = @Nom, Prenom = @Prenom, Email = @Email,
                Telephone = @Telephone, Adresse = @Adresse, DateInscription = @DateInscription
            WHERE AdherentId = @AdherentId;
            """;
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        AjouterParametres(commande, adherent);
        commande.Parameters.Add("@AdherentId", SqlDbType.Int).Value = adherent.AdherentId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("L'adhérent demandé n'existe pas.");
    }

    public void Delete(int adherentId)
    {
        if (adherentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(adherentId));
        const string sql = "DELETE FROM dbo.Adherents WHERE AdherentId = @AdherentId;";
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@AdherentId", SqlDbType.Int).Value = adherentId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("L'adhérent demandé n'existe pas.");
    }

    private static void AjouterParametres(SqlCommand commande, Adherent adherent)
    {
        commande.Parameters.Add("@Nom", SqlDbType.NVarChar, 100).Value = adherent.Nom.Trim();
        commande.Parameters.Add("@Prenom", SqlDbType.NVarChar, 100).Value = adherent.Prenom.Trim();
        commande.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = string.IsNullOrWhiteSpace(adherent.Email) ? DBNull.Value : adherent.Email.Trim();
        commande.Parameters.Add("@Telephone", SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(adherent.Telephone) ? DBNull.Value : adherent.Telephone.Trim();
        commande.Parameters.Add("@Adresse", SqlDbType.NVarChar, 250).Value = string.IsNullOrWhiteSpace(adherent.Adresse) ? DBNull.Value : adherent.Adresse.Trim();
        commande.Parameters.Add("@DateInscription", SqlDbType.DateTime2).Value = adherent.DateInscription;
    }

    private static void Valider(Adherent adherent, bool requireId)
    {
        ArgumentNullException.ThrowIfNull(adherent);
        if (requireId && adherent.AdherentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(adherent), "L'identifiant de l'adhérent doit être valide.");
        if (string.IsNullOrWhiteSpace(adherent.Nom) || string.IsNullOrWhiteSpace(adherent.Prenom))
            throw new ArgumentException("Le nom et le prénom de l'adhérent sont obligatoires.", nameof(adherent));
    }
}
