using BiblioGest.Data;
using BiblioGest.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BiblioGest.Services;

public class EmpruntService
{
    public List<Emprunt> GetAll(bool seulementEnCours = false)
    {
        const string sql = """
            SELECT EmpruntId, LivreId, AdherentId, DateEmprunt, DateRetourPrevue, DateRetourReelle
            FROM dbo.Emprunts
            WHERE @SeulementEnCours = 0 OR DateRetourReelle IS NULL
            ORDER BY DateEmprunt DESC;
            """;

        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@SeulementEnCours", SqlDbType.Bit).Value = seulementEnCours;
        connexion.Open();
        using SqlDataReader lecteur = commande.ExecuteReader();
        List<Emprunt> emprunts = [];

        while (lecteur.Read())
        {
            emprunts.Add(new Emprunt
            {
                EmpruntId = lecteur.GetInt32(0),
                LivreId = lecteur.GetInt32(1),
                AdherentId = lecteur.GetInt32(2),
                DateEmprunt = lecteur.GetDateTime(3),
                DateRetourPrevue = lecteur.GetDateTime(4),
                DateRetourReelle = lecteur.IsDBNull(5) ? null : lecteur.GetDateTime(5)
            });
        }

        return emprunts;
    }

    public void Add(Emprunt emprunt)
    {
        Valider(emprunt, requireId: false);
        const string sql = """
            INSERT INTO dbo.Emprunts (LivreId, AdherentId, DateEmprunt, DateRetourPrevue, DateRetourReelle)
            VALUES (@LivreId, @AdherentId, @DateEmprunt, @DateRetourPrevue, @DateRetourReelle);
            """;
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        AjouterParametres(commande, emprunt);
        connexion.Open();
        commande.ExecuteNonQuery();
    }

    public void Update(Emprunt emprunt)
    {
        Valider(emprunt, requireId: true);
        const string sql = """
            UPDATE dbo.Emprunts
            SET LivreId = @LivreId, AdherentId = @AdherentId,
                DateEmprunt = @DateEmprunt, DateRetourPrevue = @DateRetourPrevue,
                DateRetourReelle = @DateRetourReelle
            WHERE EmpruntId = @EmpruntId;
            """;
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        AjouterParametres(commande, emprunt);
        commande.Parameters.Add("@EmpruntId", SqlDbType.Int).Value = emprunt.EmpruntId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("L'emprunt demandé n'existe pas.");
    }

    public void Delete(int empruntId)
    {
        if (empruntId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empruntId));
        const string sql = "DELETE FROM dbo.Emprunts WHERE EmpruntId = @EmpruntId;";
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@EmpruntId", SqlDbType.Int).Value = empruntId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("L'emprunt demandé n'existe pas.");
    }

    public void EnregistrerRetour(int empruntId, DateTime dateRetour)
    {
        if (empruntId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empruntId));
        const string sql = """
            UPDATE dbo.Emprunts
            SET DateRetourReelle = @DateRetourReelle
            WHERE EmpruntId = @EmpruntId AND DateRetourReelle IS NULL;
            """;
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@DateRetourReelle", SqlDbType.DateTime2).Value = dateRetour;
        commande.Parameters.Add("@EmpruntId", SqlDbType.Int).Value = empruntId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("L'emprunt n'existe pas ou a déjà été retourné.");
    }

    private static void AjouterParametres(SqlCommand commande, Emprunt emprunt)
    {
        commande.Parameters.Add("@LivreId", SqlDbType.Int).Value = emprunt.LivreId;
        commande.Parameters.Add("@AdherentId", SqlDbType.Int).Value = emprunt.AdherentId;
        commande.Parameters.Add("@DateEmprunt", SqlDbType.DateTime2).Value = emprunt.DateEmprunt;
        commande.Parameters.Add("@DateRetourPrevue", SqlDbType.DateTime2).Value = emprunt.DateRetourPrevue;
        commande.Parameters.Add("@DateRetourReelle", SqlDbType.DateTime2).Value = emprunt.DateRetourReelle.HasValue ? emprunt.DateRetourReelle.Value : DBNull.Value;
    }

    private static void Valider(Emprunt emprunt, bool requireId)
    {
        ArgumentNullException.ThrowIfNull(emprunt);
        if (requireId && emprunt.EmpruntId <= 0)
            throw new ArgumentOutOfRangeException(nameof(emprunt), "L'identifiant de l'emprunt doit être valide.");
        if (emprunt.LivreId <= 0 || emprunt.AdherentId <= 0)
            throw new ArgumentException("Le livre et l'adhérent doivent être valides.", nameof(emprunt));
        if (emprunt.DateRetourPrevue < emprunt.DateEmprunt)
            throw new ArgumentException("La date de retour prévue ne peut pas précéder la date d'emprunt.", nameof(emprunt));
    }
}
