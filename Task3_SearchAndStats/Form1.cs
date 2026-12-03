using System;
using System.Drawing;
using System.Windows.Forms;
using Task3_SearchAndStats.Data;
using Task3_SearchAndStats.Models;

namespace Task3_SearchAndStats
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository _repository = new();
        private int? _selectedStudentId;

        private readonly TextBox txtSearch = new();
        private readonly TextBox txtName = new();
        private readonly TextBox txtMajor = new();
        private readonly NumericUpDown nudAge = new();
        private readonly ComboBox cmbCourse = new();
        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private readonly Button btnDelete = new();
        private readonly Button btnClear = new();
        private readonly DataGridView dgvStudents = new();
        private readonly Label lblCount = new();
        private readonly Label lblHighestAge = new();
        private readonly ErrorProvider errorProvider = new();

        public Form1()
        {
            InitializeComponent();
            BuildUI();
            this.Load += Form1_Load;
        }

        private void BuildUI()
        {
            this.Text = "Task 3 — Search, Stats & Courses (SchoolDb)";
            this.ClientSize = new Size(860, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F);

            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            var lblHeader = new Label
            {
                Text = "Students Search, Live Stats & Course Assignment",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                Location = new Point(25, 16),
                Size = new Size(810, 32)
            };

            // Search Bar (LIKE as you type)
            var lblSearch = new Label
            {
                Text = "Search (Name / Major / Course):",
                Location = new Point(25, 62),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            txtSearch.Location = new Point(260, 59);
            txtSearch.Size = new Size(575, 27);
            txtSearch.PlaceholderText = "Type to filter students live...";
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += (s, e) => LoadGrid(txtSearch.Text);

            // Student Input Section
            var lblName = new Label { Text = "Student Name:", Location = new Point(25, 108), AutoSize = true };
            txtName.Location = new Point(145, 105);
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 1;

            var lblMajor = new Label { Text = "Major:", Location = new Point(25, 145), AutoSize = true };
            txtMajor.Location = new Point(145, 142);
            txtMajor.Size = new Size(250, 27);
            txtMajor.TabIndex = 2;

            var lblAge = new Label { Text = "Age:", Location = new Point(25, 182), AutoSize = true };
            nudAge.Location = new Point(145, 179);
            nudAge.Size = new Size(90, 27);
            nudAge.Minimum = 15;
            nudAge.Maximum = 100;
            nudAge.Value = 20;
            nudAge.TabIndex = 3;

            // Stretch: ComboBox populated via SqlDataReader from Courses table
            var lblCourse = new Label { Text = "Course:", Location = new Point(25, 219), AutoSize = true };
            cmbCourse.Location = new Point(145, 216);
            cmbCourse.Size = new Size(250, 27);
            cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCourse.TabIndex = 4;

            // CRUD Buttons
            ConfigureButton(btnAdd, "Add", Color.DarkSlateBlue, new Point(445, 105), 5);
            ConfigureButton(btnUpdate, "Update", Color.SteelBlue, new Point(620, 105), 6);
            ConfigureButton(btnDelete, "Delete", Color.IndianRed, new Point(445, 160), 7);
            ConfigureButton(btnClear, "Clear", Color.DimGray, new Point(620, 160), 8);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearInputs();

            // DataGridView
            dgvStudents.Location = new Point(25, 265);
            dgvStudents.Size = new Size(810, 285);
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.MultiSelect = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.TabIndex = 9;
            dgvStudents.CellClick += DgvStudents_CellClick;

            // Stats Labels (ExecuteScalar)
            lblCount.Text = "Total Students: 0";
            lblCount.Location = new Point(25, 570);
            lblCount.Size = new Size(260, 28);
            lblCount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCount.ForeColor = Color.DarkSlateBlue;

            lblHighestAge.Text = "Highest Age: 0";
            lblHighestAge.Location = new Point(310, 570);
            lblHighestAge.Size = new Size(260, 28);
            lblHighestAge.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHighestAge.ForeColor = Color.Teal;

            this.Controls.AddRange(new Control[]
            {
                lblHeader, lblSearch, txtSearch,
                lblName, txtName, lblMajor, txtMajor, lblAge, nudAge, lblCourse, cmbCourse,
                btnAdd, btnUpdate, btnDelete, btnClear,
                dgvStudents, lblCount, lblHighestAge
            });

            this.AcceptButton = btnAdd;
        }

        private static void ConfigureButton(Button btn, string text, Color backColor, Point location, int tabIndex)
        {
            btn.Text = text;
            btn.Location = location;
            btn.Size = new Size(155, 42);
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.TabIndex = tabIndex;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadCoursesComboBox();
            LoadGrid();
            RefreshStats();
        }

        private void LoadCoursesComboBox()
        {
            try
            {
                var courses = _repository.GetCourses();
                cmbCourse.DataSource = courses;
                cmbCourse.DisplayMember = nameof(Course.DisplayName);
                cmbCourse.ValueMember = nameof(Course.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrid(string search = "")
        {
            try
            {
                var students = _repository.Search(search);
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = students;

                if (dgvStudents.Columns["Id"] != null)
                    dgvStudents.Columns["Id"]!.Width = 55;

                if (dgvStudents.Columns["CourseId"] != null)
                    dgvStudents.Columns["CourseId"]!.Visible = false;

                if (dgvStudents.Columns["CourseName"] != null)
                    dgvStudents.Columns["CourseName"]!.HeaderText = "Course";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshStats()
        {
            try
            {
                int count = _repository.GetStudentCount();
                int highestAge = _repository.GetHighestAge();

                lblCount.Text = $"Total Students: {count}";
                lblHighestAge.Text = $"Highest Age: {highestAge}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading stats: {ex.Message}", "Database Error",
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
                    Age = (int)nudAge.Value,
                    CourseId = cmbCourse.SelectedValue is int cid ? cid : null
                };

                _repository.Insert(student);
                LoadGrid(txtSearch.Text);
                RefreshStats();
                ClearInputs();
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
                MessageBox.Show("Please select a student row first.", "No Selection",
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
                    Age = (int)nudAge.Value,
                    CourseId = cmbCourse.SelectedValue is int cid ? cid : null
                };

                _repository.Update(student);
                LoadGrid(txtSearch.Text);
                RefreshStats();
                ClearInputs();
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
                MessageBox.Show("Please select a student row first.", "No Selection",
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
                _repository.Delete(_selectedStudentId.Value);
                LoadGrid(txtSearch.Text);
                RefreshStats();
                ClearInputs();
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
                if (student.CourseId.HasValue)
                {
                    cmbCourse.SelectedValue = student.CourseId.Value;
                }
            }
        }

        private void ClearInputs()
        {
            _selectedStudentId = null;
            txtName.Clear();
            txtMajor.Clear();
            nudAge.Value = 20;
            if (cmbCourse.Items.Count > 0) cmbCourse.SelectedIndex = 0;
            errorProvider.Clear();
            dgvStudents.ClearSelection();
            txtName.Focus();
        }
    }
}
