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
            SELECT E.EmpruntId, E.LivreId, E.AdherentId, E.DateEmprunt,
                   E.DateRetourPrevue, E.DateRetourReelle, L.ISBN, L.Titre,
                   A.Matricule, A.Prenom + N' ' + A.Nom AS NomAdherent
            FROM dbo.Emprunts E
            INNER JOIN dbo.Livres L ON L.LivreId = E.LivreId
            INNER JOIN dbo.Adherents A ON A.AdherentId = E.AdherentId
            WHERE @SeulementEnCours = 0 OR E.DateRetourReelle IS NULL
            ORDER BY E.DateEmprunt DESC, E.EmpruntId DESC;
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
                DateRetourReelle = lecteur.IsDBNull(5) ? null : lecteur.GetDateTime(5),
                ISBN = lecteur.GetString(6),
                TitreLivre = lecteur.GetString(7),
                MatriculeAdherent = lecteur.GetString(8),
                NomAdherent = lecteur.GetString(9)
            });
        }

        return emprunts;
    }

    public void Add(Emprunt emprunt)
    {
        Valider(emprunt, requireId: false);
        using SqlConnection connexion = Database.GetConnection();
        connexion.Open();
        using SqlTransaction transaction = connexion.BeginTransaction();
        try
        {
            using SqlCommand adherentActif = new(
                "SELECT COUNT(*) FROM dbo.Adherents WHERE AdherentId = @AdherentId AND EstActif = 1;",
                connexion,
                transaction);
            adherentActif.Parameters.Add("@AdherentId", SqlDbType.Int).Value = emprunt.AdherentId;
            if (Convert.ToInt32(adherentActif.ExecuteScalar()) == 0)
                throw new InvalidOperationException("L'adhérent est introuvable ou inactif.");

            using SqlCommand diminuerStock = new(
                "UPDATE dbo.Livres SET ExemplairesDisponibles = ExemplairesDisponibles - 1 WHERE LivreId = @LivreId AND ExemplairesDisponibles > 0;",
                connexion,
                transaction);
            diminuerStock.Parameters.Add("@LivreId", SqlDbType.Int).Value = emprunt.LivreId;
            if (diminuerStock.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Ce livre n'est pas disponible en exemplaire.");

            const string sql = """
                INSERT INTO dbo.Emprunts (LivreId, AdherentId, DateEmprunt, DateRetourPrevue, DateRetourReelle)
                VALUES (@LivreId, @AdherentId, @DateEmprunt, @DateRetourPrevue, @DateRetourReelle);
                """;
            using SqlCommand commande = new(sql, connexion, transaction);
            AjouterParametres(commande, emprunt);
            commande.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Update(Emprunt emprunt)
    {
        Valider(emprunt, requireId: true);
        const string sql = """
            UPDATE dbo.Emprunts
            SET DateRetourPrevue = @DateRetourPrevue
            WHERE EmpruntId = @EmpruntId
              AND @DateRetourPrevue >= DateEmprunt
              AND DateRetourReelle IS NULL;
            """;
        using SqlConnection connexion = Database.GetConnection();
        using SqlCommand commande = new(sql, connexion);
        commande.Parameters.Add("@DateRetourPrevue", SqlDbType.Date).Value = emprunt.DateRetourPrevue.Date;
        commande.Parameters.Add("@EmpruntId", SqlDbType.Int).Value = emprunt.EmpruntId;
        connexion.Open();
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("L'emprunt n'existe pas, est déjà retourné ou la date prévue précède la date d'emprunt.");
    }

    public void Delete(int empruntId)
    {
        if (empruntId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empruntId));
        using SqlConnection connexion = Database.GetConnection();
        connexion.Open();
        using SqlTransaction transaction = connexion.BeginTransaction();
        try
        {
            const string selection = "SELECT LivreId, DateRetourReelle FROM dbo.Emprunts WITH (UPDLOCK, ROWLOCK) WHERE EmpruntId = @EmpruntId;";
            int livreId;
            bool estEnCours;
            using (SqlCommand verifier = new(selection, connexion, transaction))
            {
                verifier.Parameters.Add("@EmpruntId", SqlDbType.Int).Value = empruntId;
                using SqlDataReader lecteur = verifier.ExecuteReader();
                if (!lecteur.Read())
                    throw new InvalidOperationException("L'emprunt demandé n'existe pas.");
                livreId = lecteur.GetInt32(0);
                estEnCours = lecteur.IsDBNull(1);
            }

            if (estEnCours)
                AjusterStock(connexion, transaction, livreId, 1);

            using SqlCommand commande = new(
                "DELETE FROM dbo.Emprunts WHERE EmpruntId = @EmpruntId;",
                connexion,
                transaction);
            commande.Parameters.Add("@EmpruntId", SqlDbType.Int).Value = empruntId;
            commande.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void EnregistrerRetour(int empruntId, DateTime dateRetour)
    {
        if (empruntId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empruntId));
        using SqlConnection connexion = Database.GetConnection();
        connexion.Open();
        using SqlTransaction transaction = connexion.BeginTransaction();
        try
        {
            int livreId;
            const string sql = "UPDATE dbo.Emprunts SET DateRetourReelle = @DateRetourReelle OUTPUT inserted.LivreId WHERE EmpruntId = @EmpruntId AND DateRetourReelle IS NULL;";
            using (SqlCommand commande = new(sql, connexion, transaction))
            {
                commande.Parameters.Add("@DateRetourReelle", SqlDbType.Date).Value = dateRetour.Date;
                commande.Parameters.Add("@EmpruntId", SqlDbType.Int).Value = empruntId;
                object? resultat = commande.ExecuteScalar();
                if (resultat is null || resultat == DBNull.Value)
                    throw new InvalidOperationException("L'emprunt n'existe pas ou a déjà été retourné.");
                livreId = Convert.ToInt32(resultat);
            }

            AjusterStock(connexion, transaction, livreId, 1);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void AjouterParametres(SqlCommand commande, Emprunt emprunt)
    {
        commande.Parameters.Add("@LivreId", SqlDbType.Int).Value = emprunt.LivreId;
        commande.Parameters.Add("@AdherentId", SqlDbType.Int).Value = emprunt.AdherentId;
        commande.Parameters.Add("@DateEmprunt", SqlDbType.Date).Value = emprunt.DateEmprunt.Date;
        commande.Parameters.Add("@DateRetourPrevue", SqlDbType.Date).Value = emprunt.DateRetourPrevue.Date;
        commande.Parameters.Add("@DateRetourReelle", SqlDbType.Date).Value = emprunt.DateRetourReelle.HasValue ? emprunt.DateRetourReelle.Value.Date : DBNull.Value;
    }

    private static void AjusterStock(
        SqlConnection connexion,
        SqlTransaction transaction,
        int livreId,
        int variation)
    {
        const string sql = "UPDATE dbo.Livres SET ExemplairesDisponibles = ExemplairesDisponibles + @Variation WHERE LivreId = @LivreId AND ExemplairesDisponibles + @Variation >= 0 AND ExemplairesDisponibles + @Variation <= NombreExemplaires;";
        using SqlCommand commande = new(sql, connexion, transaction);
        commande.Parameters.Add("@Variation", SqlDbType.Int).Value = variation;
        commande.Parameters.Add("@LivreId", SqlDbType.Int).Value = livreId;
        if (commande.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Le stock du livre ne peut pas être ajusté. Vérifiez le nombre d'exemplaires.");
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
