using System;
using System.Drawing;
using System.Windows.Forms;
using Task2_StudentsCRUD.Data;
using Task2_StudentsCRUD.Models;

namespace Task2_StudentsCRUD
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository _repository = new();
        private int? _selectedStudentId;

        private readonly TextBox txtName = new();
        private readonly TextBox txtMajor = new();
        private readonly NumericUpDown nudAge = new();
        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private readonly Button btnDelete = new();
        private readonly Button btnClear = new();
        private readonly DataGridView dgvStudents = new();
        private readonly Label lblStatus = new();
        private readonly ErrorProvider errorProvider = new();

        public Form1()
        {
            InitializeComponent();
            BuildUI();
            this.Load += Form1_Load;
        }

        private void BuildUI()
        {
            this.Text = "Task 2 — Students CRUD (SchoolDb)";
            this.ClientSize = new Size(780, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F);

            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            var lblHeader = new Label
            {
                Text = "Student Registry — CRUD Operations",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                Location = new Point(25, 16),
                Size = new Size(730, 32)
            };

            // Name
            var lblName = new Label { Text = "Student Name:", Location = new Point(25, 65), AutoSize = true };
            txtName.Location = new Point(145, 62);
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 0;

            // Major
            var lblMajor = new Label { Text = "Major:", Location = new Point(25, 105), AutoSize = true };
            txtMajor.Location = new Point(145, 102);
            txtMajor.Size = new Size(250, 27);
            txtMajor.TabIndex = 1;

            // Age
            var lblAge = new Label { Text = "Age:", Location = new Point(25, 145), AutoSize = true };
            nudAge.Location = new Point(145, 142);
            nudAge.Size = new Size(100, 27);
            nudAge.Minimum = 15;
            nudAge.Maximum = 100;
            nudAge.Value = 20;
            nudAge.TabIndex = 2;

            // CRUD Buttons
            ConfigureButton(btnAdd, "Add", Color.DarkSlateBlue, new Point(430, 60), 3);
            ConfigureButton(btnUpdate, "Update", Color.SteelBlue, new Point(595, 60), 4);
            ConfigureButton(btnDelete, "Delete", Color.IndianRed, new Point(430, 112), 5);
            ConfigureButton(btnClear, "Clear", Color.DimGray, new Point(595, 112), 6);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearInputs();

            // Grid
            dgvStudents.Location = new Point(25, 195);
            dgvStudents.Size = new Size(730, 305);
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.MultiSelect = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.TabIndex = 7;
            dgvStudents.CellClick += DgvStudents_CellClick;

            // Status
            lblStatus.Text = "Ready.";
            lblStatus.Location = new Point(25, 515);
            lblStatus.Size = new Size(730, 25);
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.DarkSlateGray;

            this.Controls.AddRange(new Control[]
            {
                lblHeader, lblName, txtName, lblMajor, txtMajor, lblAge, nudAge,
                btnAdd, btnUpdate, btnDelete, btnClear, dgvStudents, lblStatus
            });

            this.AcceptButton = btnAdd;
        }

        private static void ConfigureButton(Button btn, string text, Color backColor, Point location, int tabIndex)
        {
            btn.Text = text;
            btn.Location = location;
            btn.Size = new Size(150, 40);
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.TabIndex = tabIndex;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadStudentsGrid();
        }

        private void LoadStudentsGrid()
        {
            try
            {
                var list = _repository.GetAll();
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = list;

                if (dgvStudents.Columns["Id"] != null)
                {
                    dgvStudents.Columns["Id"]!.Width = 60;
                }

                lblStatus.Text = $"Loaded {list.Count} student(s) from SchoolDb.";
                lblStatus.ForeColor = Color.DarkSlateGray;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            errorProvider.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider.SetError(txtName, "Student name is required.");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtMajor.Text))
            {
                errorProvider.SetError(txtMajor, "Major is required.");
                valid = false;
            }

            return valid;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                var student = new Student
                {
                    Name = txtName.Text.Trim(),
                    Major = txtMajor.Text.Trim(),
                    Age = (int)nudAge.Value
                };

                int newId = _repository.Insert(student);
                LoadStudentsGrid();
                ClearInputs();

                lblStatus.Text = $"Added student '{student.Name}' (ID: {newId}).";
                lblStatus.ForeColor = Color.ForestGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add student: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedStudentId is null)
            {
                MessageBox.Show("Please select a student row from the grid first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            try
            {
                var student = new Student
                {
                    Id = _selectedStudentId.Value,
                    Name = txtName.Text.Trim(),
                    Major = txtMajor.Text.Trim(),
                    Age = (int)nudAge.Value
                };

                if (_repository.Update(student))
                {
                    LoadStudentsGrid();
                    ClearInputs();
                    lblStatus.Text = $"Updated student ID {student.Id}.";
                    lblStatus.ForeColor = Color.SteelBlue;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update student: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedStudentId is null)
            {
                MessageBox.Show("Please select a student row from the grid first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Delete selected student (ID: {_selectedStudentId.Value})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                int idToDelete = _selectedStudentId.Value;
                if (_repository.Delete(idToDelete))
                {
                    LoadStudentsGrid();
                    ClearInputs();
                    lblStatus.Text = $"Deleted student ID {idToDelete}.";
                    lblStatus.ForeColor = Color.IndianRed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete student: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvStudents.Rows[e.RowIndex].DataBoundItem is Student student)
            {
                _selectedStudentId = student.Id;
                txtName.Text = student.Name;
                txtMajor.Text = student.Major;
                nudAge.Value = Math.Clamp(student.Age, (int)nudAge.Minimum, (int)nudAge.Maximum);
                lblStatus.Text = $"Selected student ID {student.Id}: {student.Name}";
                lblStatus.ForeColor = Color.DarkSlateBlue;
            }
        }

        private void ClearInputs()
        {
            _selectedStudentId = null;
            txtName.Clear();
            txtMajor.Clear();
            nudAge.Value = 20;
            errorProvider.Clear();
            dgvStudents.ClearSelection();
            txtName.Focus();
        }
    }
}
