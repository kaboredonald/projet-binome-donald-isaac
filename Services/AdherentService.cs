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
            SELECT AdherentId, Matricule, Nom, Prenom, Email, Telephone,
                   DateInscription, EstActif
            FROM dbo.Adherents
            WHERE Matricule LIKE @Recherche OR Nom LIKE @Recherche
               OR Prenom LIKE @Recherche OR Email LIKE @Recherche
               OR Telephone LIKE @Recherche
            ORDER BY Nom, Prenom;
            """;

        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@Recherche", SqlDbType.NVarChar, 254).Value = $"%{recherche}%";
        connexion.Open();
        using SqlDataReader lecteur = commande.ExecuteReader();
        List<Adherent> adherents = [];

        while (lecteur.Read())
        {
            adherents.Add(new Adherent
            {
                AdherentId = lecteur.GetInt32(0),
                Matricule = lecteur.GetString(1),
                Nom = lecteur.GetString(2),
                Prenom = lecteur.GetString(3),
                Email = lecteur.IsDBNull(4) ? string.Empty : lecteur.GetString(4),
                Telephone = lecteur.IsDBNull(5) ? string.Empty : lecteur.GetString(5),
                DateInscription = lecteur.GetDateTime(6),
                EstActif = lecteur.GetBoolean(7)
            });
        }

        return adherents;
    }

    public void Add(Adherent adherent)
    {
        Valider(adherent, requireId: false);
        const string sql = """
            INSERT INTO dbo.Adherents
                (Matricule, Nom, Prenom, Email, Telephone, DateInscription, EstActif)
            VALUES
                (@Matricule, @Nom, @Prenom, @Email, @Telephone, @DateInscription, @EstActif);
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
            SET Matricule = @Matricule, Nom = @Nom, Prenom = @Prenom,
                Email = @Email, Telephone = @Telephone,
                DateInscription = @DateInscription, EstActif = @EstActif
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

        using SqlConnection connexion = Database.GetConnection();
        connexion.Open();
        using SqlTransaction transaction = connexion.BeginTransaction();
        try
        {
            using SqlCommand verifier = new(
                "SELECT COUNT(*) FROM dbo.Emprunts WHERE AdherentId = @AdherentId;",
                connexion,
                transaction);
            verifier.Parameters.Add("@AdherentId", SqlDbType.Int).Value = adherentId;
            if (Convert.ToInt32(verifier.ExecuteScalar()) > 0)
                throw new InvalidOperationException(
                    "Cet adhérent a des emprunts enregistrés et ne peut pas être supprimé.");

            using SqlCommand commande = new(
                "DELETE FROM dbo.Adherents WHERE AdherentId = @AdherentId;",
                connexion,
                transaction);
            commande.Parameters.Add("@AdherentId", SqlDbType.Int).Value = adherentId;
            if (commande.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("L'adhérent demandé n'existe pas.");
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void AjouterParametres(SqlCommand commande, Adherent adherent)
    {
        commande.Parameters.Add("@Matricule", SqlDbType.NVarChar, 30).Value = adherent.Matricule.Trim();
        commande.Parameters.Add("@Nom", SqlDbType.NVarChar, 100).Value = adherent.Nom.Trim();
        commande.Parameters.Add("@Prenom", SqlDbType.NVarChar, 100).Value = adherent.Prenom.Trim();
        commande.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = string.IsNullOrWhiteSpace(adherent.Email) ? DBNull.Value : adherent.Email.Trim();
        commande.Parameters.Add("@Telephone", SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(adherent.Telephone) ? DBNull.Value : adherent.Telephone.Trim();
        commande.Parameters.Add("@DateInscription", SqlDbType.Date).Value = adherent.DateInscription.Date;
        commande.Parameters.Add("@EstActif", SqlDbType.Bit).Value = adherent.EstActif;
    }

    private static void Valider(Adherent adherent, bool requireId)
    {
        ArgumentNullException.ThrowIfNull(adherent);
        if (requireId && adherent.AdherentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(adherent), "L'identifiant de l'adhérent doit être valide.");
        if (string.IsNullOrWhiteSpace(adherent.Matricule) || adherent.Matricule.Trim().Length > 30)
            throw new ArgumentException("Le matricule est obligatoire (30 caractères maximum).", nameof(adherent));
        if (string.IsNullOrWhiteSpace(adherent.Nom) || adherent.Nom.Trim().Length > 100
            || string.IsNullOrWhiteSpace(adherent.Prenom) || adherent.Prenom.Trim().Length > 100)
            throw new ArgumentException("Le nom et le prénom sont obligatoires (100 caractères maximum).", nameof(adherent));
        if (adherent.Email.Trim().Length > 150 || adherent.Telephone.Trim().Length > 30)
            throw new ArgumentException("L'e-mail ne doit pas dépasser 150 caractères et le téléphone 30 caractères.", nameof(adherent));
    }
}
