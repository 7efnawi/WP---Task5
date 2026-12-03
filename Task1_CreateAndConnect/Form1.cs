using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Task1_CreateAndConnect
{
    public partial class Form1 : Form
    {
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=SchoolDb;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly Label lblTitle = new();
        private readonly Label lblConnString = new();
        private readonly Button btnTestConnection = new();
        private readonly Label lblState = new();
        private readonly Label lblDetails = new();
        private readonly DataGridView dgvPreview = new();

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Task 1 — Create & Connect (SchoolDb)";
            this.ClientSize = new Size(600, 440);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F);

            lblTitle.Text = "SchoolDb Connection Tester";
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.Location = new Point(25, 18);
            lblTitle.Size = new Size(550, 32);

            lblConnString.Text = $"Connection: {ConnectionString}";
            lblConnString.Font = new Font("Consolas", 8.5F);
            lblConnString.ForeColor = Color.DimGray;
            lblConnString.Location = new Point(25, 56);
            lblConnString.Size = new Size(550, 24);

            btnTestConnection.Text = "Test Connection & Load Students";
            btnTestConnection.Location = new Point(25, 88);
            btnTestConnection.Size = new Size(250, 40);
            btnTestConnection.BackColor = Color.DarkSlateBlue;
            btnTestConnection.ForeColor = Color.White;
            btnTestConnection.FlatStyle = FlatStyle.Flat;
            btnTestConnection.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTestConnection.Cursor = Cursors.Hand;
            btnTestConnection.Click += BtnTestConnection_Click;

            lblState.Text = "conn.State: Closed";
            lblState.Location = new Point(290, 94);
            lblState.Size = new Size(285, 28);
            lblState.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblState.ForeColor = Color.DarkSlateGray;

            lblDetails.Text = "Click the button to test SqlConnection to SchoolDb.";
            lblDetails.Location = new Point(25, 138);
            lblDetails.Size = new Size(550, 24);
            lblDetails.ForeColor = Color.DimGray;

            dgvPreview.Location = new Point(25, 172);
            dgvPreview.Size = new Size(550, 240);
            dgvPreview.ReadOnly = true;
            dgvPreview.AllowUserToAddRows = false;
            dgvPreview.AllowUserToDeleteRows = false;
            dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPreview.BackgroundColor = Color.White;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblConnString);
            this.Controls.Add(btnTestConnection);
            this.Controls.Add(lblState);
            this.Controls.Add(lblDetails);
            this.Controls.Add(dgvPreview);
        }

        private void BtnTestConnection_Click(object? sender, EventArgs e)
        {
            using var conn = new SqlConnection(ConnectionString);
            try
            {
                conn.Open();

                // Show conn.State directly as required by Task 1
                lblState.Text = $"conn.State: {conn.State}";
                lblState.ForeColor = conn.State == ConnectionState.Open
                    ? Color.ForestGreen
                    : Color.DarkOrange;

                lblDetails.Text = $"Connected to '{conn.Database}' on '{conn.DataSource}' (Server v{conn.ServerVersion}).";
                lblDetails.ForeColor = Color.ForestGreen;

                // Preview the 3 seeded rows from Students table
                using var cmd = new SqlCommand("SELECT Id, Name, Major, Age FROM dbo.Students ORDER BY Id;", conn);
                using var reader = cmd.ExecuteReader();
                var table = new DataTable();
                table.Load(reader);
                dgvPreview.DataSource = table;

                MessageBox.Show(
                    $"Connection State: {conn.State}\nDatabase: {conn.Database}\nRows Loaded: {table.Rows.Count}",
                    "Connection Test Succeeded",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (SqlException ex)
            {
                lblState.Text = $"conn.State: {conn.State}";
                lblState.ForeColor = Color.Crimson;
                lblDetails.Text = $"SQL Error ({ex.Number}): {ex.Message}";
                lblDetails.ForeColor = Color.Crimson;

                MessageBox.Show(
                    $"Failed to connect to SchoolDb.\nState: {conn.State}\nError: {ex.Message}",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
