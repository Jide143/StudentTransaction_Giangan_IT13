using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace StudentTransaction_Giangan_IT13
{
    public partial class Form1 : Form
    {
        private string connectionString =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DB_StudentTransaction_Giangan_IT13;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        // -----------------------------------------------------
        // LOAD DATA INTO DATAGRIDVIEW
        // -----------------------------------------------------
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Students";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data:\n" + ex.Message);
            }
        }

        // -----------------------------------------------------
        // ADD STUDENT
        // -----------------------------------------------------
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text == "" || cboCourse.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Students
                                     (FullName, DateOfBirth, Course, ContactNo)
                                     VALUES (@FullName, @DOB, @Course, @Contact)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpDateOfBirth.Value);
                    cmd.Parameters.AddWithValue("@Course", cboCourse.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Contact", txtContactNo.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Added Successfully!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while adding student:\n" + ex.Message);
            }
        }

        // -----------------------------------------------------
        // VIEW STUDENTS
        // -----------------------------------------------------
        private void btnView_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // -----------------------------------------------------
        // UPDATE STUDENT
        // -----------------------------------------------------
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            int studentID = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["StudentID"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE Students SET
                                     FullName=@FullName,
                                     DateOfBirth=@DOB,
                                     Course=@Course,
                                     ContactNo=@Contact
                                     WHERE StudentID=@ID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", studentID);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpDateOfBirth.Value);
                    cmd.Parameters.AddWithValue("@Course", cboCourse.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Contact", txtContactNo.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Updated Successfully!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while updating student:\n" + ex.Message);
            }
        }

        // -----------------------------------------------------
        // DELETE STUDENT
        // -----------------------------------------------------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete.");
                return;
            }

            int studentID = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["StudentID"].Value);

            if (MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo)
                == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Students WHERE StudentID=@ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", studentID);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Deleted Successfully!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting student:\n" + ex.Message);
            }
        }

        // -----------------------------------------------------
        // SEARCH
        // -----------------------------------------------------
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (keyword == "")
            {
                MessageBox.Show("Enter a name to search.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT * FROM Students 
                                     WHERE FullName LIKE @Search";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Search", "%" + keyword + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed:\n" + ex.Message);
            }
        }

        // -----------------------------------------------------
        // CLEAR
        // -----------------------------------------------------
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtContactNo.Clear();
            txtSearch.Clear();
            cboCourse.SelectedIndex = -1;
            dtpDateOfBirth.Value = DateTime.Now;
        }

        // -----------------------------------------------------
        // LOAD
        // -----------------------------------------------------
        private void Form1_Load(object sender, EventArgs e)
        {
            cboCourse.Items.Add("Information Technology");
            cboCourse.Items.Add("Business Administration");
            cboCourse.Items.Add("Engineering");
            cboCourse.Items.Add("Nursing");

            LoadData();
        }
    }
}
