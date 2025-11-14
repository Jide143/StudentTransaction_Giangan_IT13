using System.Windows.Forms;

namespace StudentTransaction_Giangan_IT13
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel LeftPanel;

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.Label lblContact;

        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtContactNo;
        private System.Windows.Forms.ComboBox cboCourse;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.DataGridView dgvStudents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.LeftPanel = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();

            this.lblFullName = new System.Windows.Forms.Label();
            this.lblDOB = new System.Windows.Forms.Label();
            this.lblCourse = new System.Windows.Forms.Label();
            this.lblContact = new System.Windows.Forms.Label();

            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtContactNo = new System.Windows.Forms.TextBox();
            this.cboCourse = new System.Windows.Forms.ComboBox();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();

            this.dgvStudents = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // FORM SETTINGS
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.Text = "Student Transaction System";
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Load += new System.EventHandler(this.Form1_Load);

            // LEFT PANEL
            this.LeftPanel.BackColor = System.Drawing.Color.White;
            this.LeftPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LeftPanel.Location = new System.Drawing.Point(20, 20);
            this.LeftPanel.Size = new System.Drawing.Size(360, 550);

            // HEADER
            this.lblHeader.Text = "Student Information";
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblHeader.Location = new System.Drawing.Point(20, 20);
            this.lblHeader.AutoSize = true;

            // FULL NAME
            this.lblFullName.Text = "Full Name";
            this.lblFullName.Location = new System.Drawing.Point(20, 70);
            this.txtFullName.Location = new System.Drawing.Point(20, 95);
            this.txtFullName.Size = new System.Drawing.Size(300, 30);

            // DOB
            this.lblDOB.Text = "Date of Birth";
            this.lblDOB.Location = new System.Drawing.Point(20, 140);
            this.dtpDateOfBirth.Location = new System.Drawing.Point(20, 165);
            this.dtpDateOfBirth.Size = new System.Drawing.Size(300, 30);

            // COURSE
            this.lblCourse.Text = "Course";
            this.lblCourse.Location = new System.Drawing.Point(20, 210);
            this.cboCourse.Location = new System.Drawing.Point(20, 235);
            this.cboCourse.Size = new System.Drawing.Size(300, 30);
            this.cboCourse.DropDownStyle = ComboBoxStyle.DropDownList;

            // CONTACT
            this.lblContact.Text = "Contact No";
            this.lblContact.Location = new System.Drawing.Point(20, 280);
            this.txtContactNo.Location = new System.Drawing.Point(20, 305);
            this.txtContactNo.Size = new System.Drawing.Size(300, 30);

            // BUTTONS
            StyleButton(this.btnAdd, "Add", 20, 360);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            StyleButton(this.btnUpdate, "Update", 180, 360);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            StyleButton(this.btnDelete, "Delete", 20, 410);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            StyleButton(this.btnClear, "Clear", 180, 410);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.LeftPanel.Controls.AddRange(new Control[]
            {
                lblHeader, lblFullName, txtFullName,
                lblDOB, dtpDateOfBirth,
                lblCourse, cboCourse,
                lblContact, txtContactNo,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            // SEARCH BAR
            this.txtSearch.Location = new System.Drawing.Point(400, 20);
            this.txtSearch.Size = new System.Drawing.Size(350, 30);
            StyleButton(this.btnSearch, "Search", 760, 20);
            this.btnSearch.Size = new System.Drawing.Size(120, 32);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // DATAGRIDVIEW
            this.dgvStudents.Location = new System.Drawing.Point(400, 70);
            this.dgvStudents.Size = new System.Drawing.Size(680, 500);
            this.dgvStudents.BackgroundColor = System.Drawing.Color.White;
            this.dgvStudents.BorderStyle = BorderStyle.FixedSingle;

            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.MultiSelect = false;

            this.dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.dgvStudents.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            // ADD CONTROLS TO FORM
            this.Controls.Add(this.LeftPanel);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dgvStudents);

            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // BUTTON STYLING
        private void StyleButton(Button btn, string text, int x, int y)
        {
            btn.Text = text;
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(140, 40);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);

            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(31, 97, 141);
        }
    }
}
