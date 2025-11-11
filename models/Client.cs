namespace GestionApp.models
{
    public class Client
    {
        // Propriétés publiques
        public int Id { get; set; } // doit être public pour accéder depuis Database.cs
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;

        // Constructeur complet
        public Client(int id, string nom, string prenom, string adresse, string telephone)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
            Adresse = adresse;
            Telephone = telephone;
        }

        // Constructeur sans Id pour insertion
        public Client(string nom, string prenom, string adresse, string telephone)
        {
            Nom = nom;
            Prenom = prenom;
            Adresse = adresse;
            Telephone = telephone;
        }

        // Constructeur par défaut (utile pour DataReader + ORM éventuel)
        public Client() { }
    }
}
