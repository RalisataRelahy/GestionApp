public class PageStats : UserControl
{
    public PageStats()
    {
        Label lbl = new Label();
        lbl.Text = "Statistiques à venir...";
        lbl.Dock = DockStyle.Fill;
        lbl.TextAlign = ContentAlignment.MiddleCenter;
        this.Controls.Add(lbl);
    }
}
