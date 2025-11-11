using System;
using System.Windows.Forms;
using System.Drawing;

namespace GestionApp.pages
{
    public class Acceuil : UserControl  // <- pas de ()
    {
        public Acceuil()
        {
            Label lbl = new Label();
            lbl.Text = "Bienvenue sur GestionApp !";
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lbl);
        }
    }
}
