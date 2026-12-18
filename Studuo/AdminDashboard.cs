using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studuo
{
    public partial class AdminDashboard : Form
    {

        int adminId;
        string connectionString = "data source=X3RGE\\SQLEXPRESS; database=PP; integrated security=SSPI";
        public AdminDashboard()
        {
            InitializeComponent();
        }

        public AdminDashboard(int adminId)
        {
            InitializeComponent();
            this.adminId = adminId;
            LoadAdminName();
            ShowPanel(overviewpanel);
        }


        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void ShowPanel(Panel selectedPanel)
        {
            overviewpanel.Visible = false;
            managestudentspanel.Visible = false;
            managerequestpanel.Visible = false;
            addmoderatorpanel.Visible = false;
            managetutorspanel.Visible = false;

            selectedPanel.Visible = true;
            selectedPanel.BringToFront();
        }
        private void LoadAdminName()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT AdminName FROM Admins WHERE AdminId = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", adminId);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        label2.Text = "Welcome, " + result.ToString();
                    }
                    else
                    {
                        label2.Text = "Welcome, Admin";
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowPanel(overviewpanel);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowPanel(managestudentspanel);
            FillDataGridView();

        }
        private void FillDataGridView()
        {
            string query = @"SELECT 
                        StudentId,
                        UId,
                        Name,
                        Email,
                        Gender,
                        DOB,
                        PendingReq,
                        Done
                     FROM Student";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);

                    dataGridView1.DataSource = dataTable;
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string searchValue = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"SELECT 
                    StudentId,
                    UId,
                    Name,
                    Email,
                    Gender,
                    DOB,
                    IsTutor,
                    PendingReq,
                    Done
                 FROM Student
                 WHERE CAST(StudentId AS NVARCHAR(50)) LIKE @searchTerm
                    OR UId LIKE @searchTerm
                    OR Name LIKE @searchTerm
                    OR Email LIKE @searchTerm";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", "%" + searchValue + "%");

                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);

                    dataGridView1.DataSource = dataTable;

                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No matching rows found.", "Search Result",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
          
            }
            
        }


        private void button8_Click(object sender, EventArgs e)
        {
            
        
            string idText = textBox1.Text.Trim();

            if (!int.TryParse(idText, out int studentId))
            {
                MessageBox.Show("Please enter a valid Student ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student's profile?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                   
                    bool isTutor = false;
                    string checkQuery = "SELECT IsTutor FROM Student WHERE StudentId = @Id";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection, transaction))
                    {
                        checkCmd.Parameters.AddWithValue("@Id", studentId);
                        object value = checkCmd.ExecuteScalar();

                        if (value == null)
                        {
                            transaction.Rollback();
                            MessageBox.Show("No student was found with this ID.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        isTutor = value != DBNull.Value && Convert.ToBoolean(value);
                    }

                    if (isTutor)
                    {
                        string deleteTutor = "DELETE FROM Tutor WHERE StudentId = @Id";
                        using (SqlCommand cmd = new SqlCommand(deleteTutor, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Id", studentId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                  
                    string deleteStudent = "DELETE FROM Student WHERE StudentId = @Id";
                    int rowsAffected;
                    using (SqlCommand cmd = new SqlCommand(deleteStudent, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Id", studentId);
                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Profile deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBox1.Clear();
                        FillDataGridView();
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Delete failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void FillTutorDataGridView()
        {
            string query = @"SELECT 
                    T.TutorId,
                    T.StudentId,
                    S.UId,
                    S.Name,
                    S.Email,
                    S.Gender,
                    S.DOB,
                    T.Cgpa,
                    T.Nid,
                    T.IsActive
                 FROM Tutors T
                 INNER JOIN Student S
                 ON T.StudentId = S.StudentId
                 WHERE T.IsActive = 1";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);


                    dataGridView2.DataSource = dataTable;
                }
            }
        }
        private void FillTutorDataGridView2()
        {
            string query = @"SELECT 
                    T.TutorId,
                    T.StudentId,
                    S.UId,
                    S.Name,
                    S.Email,
                    S.Gender,
                    S.DOB,
                    T.Cgpa,
                    T.Nid,
                    T.IsActive
                 FROM Tutors T
                 INNER JOIN Student S
                 ON T.StudentId = S.StudentId
                 WHERE T.IsActive = ";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);


                    dataGridView3.DataSource = dataTable;
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            ShowPanel(managetutorspanel);
            FillTutorDataGridView();
            FillTutorDataGridView2();


        }

        private void button9_Click(object sender, EventArgs e)
        {

        }
    }
    }

