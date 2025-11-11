using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionApp.models
{
    public class Produit
    {
        public int Id_produit;
        public string Name_produit { get; set; } = string.Empty;
        public int PV_unitaire { get; set; }
        public int PA_unitaire { get; set; }
        public DateTime Jour_achat { get; set; } 

        public Produit(int id, string np, int pv,int pa)
        {
            this.Id_produit = id;
            this.Name_produit = np;
            this.PV_unitaire = pv;
            this.PA_unitaire = pa;
            this.Jour_achat = DateTime.Now;
        }
        public Produit(string np, int pv, int pa)
        {
            this.Name_produit = np;
            this.PV_unitaire = pv;
            this.PA_unitaire = pa;
            this.Jour_achat = DateTime.Now;
        }
        public Produit() { }
    }
}
