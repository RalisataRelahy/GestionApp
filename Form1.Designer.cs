namespace GestionApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelContainer;
        private Panel menuPanel;
        private Button btnAccueil;
        private Button btnClients;
        private Button btnStats;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuPanel = new Panel();
            label1 = new Label();
            flow = new FlowLayoutPanel();
            btnStats = new Button();
            btnClients = new Button();
            btnAccueil = new Button();
            panelContainer = new Panel();
            menuPanel.SuspendLayout();
            flow.SuspendLayout();
            SuspendLayout();
            // 
            // menuPanel
            // 
            menuPanel.BackColor = Color.LightGray;
            menuPanel.Controls.Add(label1);
            menuPanel.Controls.Add(flow);
            menuPanel.Dock = DockStyle.Top;
            menuPanel.Location = new Point(0, 0);
            menuPanel.Name = "menuPanel";
            menuPanel.Size = new Size(1391, 150);
            menuPanel.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label1.Location = new Point(20, 150);
            label1.Name = "label1";
            label1.Size = new Size(189, 50);
            label1.TabIndex = 0;
            label1.Text = "E-Gestion";
            // 
            // flow
            // 
            flow.Controls.Add(btnStats);
            flow.Controls.Add(btnClients);
            flow.Controls.Add(btnAccueil);
            flow.Dock = DockStyle.Fill;
            flow.FlowDirection = FlowDirection.RightToLeft;
            flow.Location = new Point(0, 0);
            flow.Name = "flow";
            flow.Padding = new Padding(0, 30, 20, 0);
            flow.Size = new Size(1391, 150);
            flow.TabIndex = 1;
            flow.WrapContents = false;
            // 
            // btnStats
            // 
            btnStats.Location = new Point(1247, 33);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(121, 34);
            btnStats.TabIndex = 0;
            btnStats.Text = "Stats";
            btnStats.Click += btnStats_Click;
            // 
            // btnClients
            // 
            btnClients.Location = new Point(1121, 33);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(120, 34);
            btnClients.TabIndex = 1;
            btnClients.Text = "Clients";
            btnClients.Click += btnClients_Click;
            // 
            // btnAccueil
            // 
            btnAccueil.Location = new Point(987, 33);
            btnAccueil.Name = "btnAccueil";
            btnAccueil.Size = new Size(128, 34);
            btnAccueil.TabIndex = 2;
            btnAccueil.Text = "Accueil";
            btnAccueil.Click += btnAccueil_Click;
            // 
            // panelContainer
            // 
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 150);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1391, 782);
            panelContainer.TabIndex = 0;
            // 
            // Form1
            // 
            ClientSize = new Size(1391, 932);
            Controls.Add(panelContainer);
            Controls.Add(menuPanel);
            Name = "Form1";
            Text = "GestionApp";
            menuPanel.ResumeLayout(false);
            menuPanel.PerformLayout();
            flow.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Label label1;
        private FlowLayoutPanel flow;
    }
}
