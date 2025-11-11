using System;
using System.Windows.Forms;
using GestionApp.pages;

namespace GestionApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Charger la page d'accueil au démarrage
            LoadPage(new Acceuil());
        }

        // Méthode pour charger un UserControl dans le panel
        private void LoadPage(UserControl page)
        {
            panelContainer.Controls.Clear();
            page.Dock = DockStyle.Fill;
            panelContainer.Controls.Add(page);
        }

        // Événements des boutons de navigation
        private void btnAccueil_Click(object sender, EventArgs e)
        {
            LoadPage(new Acceuil());
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            LoadPage(new PageClients());
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            LoadPage(new PageStats());
        }
    }
}
