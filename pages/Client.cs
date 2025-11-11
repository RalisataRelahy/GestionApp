using GestionApp.services;

public class PageClients : UserControl
{
    private DataGridView dgvClients;
    public PageClients()
    {
        dgvClients = new DataGridView();
        dgvClients.Dock = DockStyle.Fill;
        dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.Controls.Add(dgvClients);

        // Charger les clients depuis la base
        dgvClients.DataSource = Database.GetAllClients();
    }
}
