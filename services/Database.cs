using GestionApp.models;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Collections.Generic;

namespace GestionApp.services
{
    public class Database
    {
        private static string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gestion.db");

        public static void InitDatabase()
        {
            try
            {
                if (!File.Exists(dbPath))
                    Console.WriteLine("Création de la base de données locale...");

                using var connection = new SqliteConnection($"Data Source={dbPath}");
                connection.Open();

                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Clients (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                nom TEXT NOT NULL,
                prenom TEXT NOT NULL,
                adresse TEXT NOT NULL,
                tel TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXITS Produits(
                id_prod INTEGER PRIMARY KEY AUTOINCREMENT,
                name_produit TEXT NOT NULL,
                pv INTEGER NOT NULL,
                pa INTEGER NOT NULL,
                jourAchat TEXT NOT NULL
            );";
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur DB : " + ex.Message);
            }
        }


        public static int AjouterClient(Client client)
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                //string n = client.Nom;
                //string p = client.Prenom;
                //string a = client.Adresse;
                //string t = client.Telephone;
                cmd.CommandText = @"
                    INSERT INTO Clients(nom, prenom, adresse, tel)
                    VALUES(@nom, @prenom, @adresse, @tel);
                    SELECT last_insert_rowid();"; // retourne l'ID généré
                cmd.Parameters.AddWithValue("@nom", client.Nom);
                cmd.Parameters.AddWithValue("@prenom", client.Prenom);
                cmd.Parameters.AddWithValue("@adresse", client.Adresse);
                cmd.Parameters.AddWithValue("@tel", client.Telephone);

                object? result = cmd.ExecuteScalar();
                if (result is long id)
                    return (int)id;
                else
                    throw new InvalidOperationException("Impossible de récupérer l'ID du client inséré.");
            }
        }


        public static List<Client> GetAllClients()
        {
            var clients = new List<Client>();
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT id, nom, prenom, adresse, tel FROM Clients;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clients.Add(new Client(
                            reader.GetString(1), // nom
                            reader.GetString(2), // prenom
                            reader.GetString(3), // adresse
                            reader.GetString(4)  // tel
                        )
                        { Id = reader.GetInt32(0) });
                    }
                }
            }
            return clients;
        }
        public static void SupprimerClient(int id)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Clients WHERE id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static int AjouterProduits(Produit newProduit)
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                //string n = client.Nom;
                //string p = client.Prenom;
                //string a = client.Adresse;
                //string t = client.Telephone;
                cmd.CommandText = @"
                    INSERT INTO Produits(name_produit, pv, pa,jourAchat )
                    VALUES(@nameProduit, @pv, @pa, @jourAchat);
                    SELECT last_insert_rowid();"; // retourne l'ID généré
                cmd.Parameters.AddWithValue("@nameProduit", newProduit.Name_produit);
                cmd.Parameters.AddWithValue("@pv", newProduit.PV_unitaire);
                cmd.Parameters.AddWithValue("@pa", newProduit.PA_unitaire);
                cmd.Parameters.AddWithValue("@jourAchat", newProduit.Jour_achat.ToString());

                object? result = cmd.ExecuteScalar();
                if (result is long id)
                    return (int)id;
                else
                    throw new InvalidOperationException("Impossible de récupérer l'ID du client inséré.");
            }
        }
        public static List<Produit> GetAllProduit()
        {
            var produits = new List<Produit>();
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT id_prod, name_produit, pv, pa,jourAchat  FROM Produits;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        produits.Add(new Produit(
                            reader.GetString(1), // nom_produit
                            reader.GetInt32(2), // pv
                            reader.GetInt32(3) // pa
                        )
                        { Id_produit = reader.GetInt32(0), Jour_achat = reader.GetDateTime(4) });
                    }
                }
            }
            return produits;
        }
    }
}