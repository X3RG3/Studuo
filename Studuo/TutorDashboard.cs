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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Studuo
{
    public partial class TutorDashboard : Form
    {
        public TutorDashboard()
        {
            InitializeComponent();
        }
        int tutorId;
        string connectionString = "data source=X3RGE\\SQLEXPRESS; database=PP; integrated security=SSPI";
        public TutorDashboard(int tutorId)
        {
            InitializeComponent();
            this.tutorId = tutorId;
            ShowPanel(overviewpanel);
            LoadTutorName();
            FillTutorSessionsDataGridView();
            LoadTutorRequestCounts();
        }

        private void LoadTutorName()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT Name FROM Student WHERE StudentID = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", tutorId);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        label9.Text = "Welcome, " + result.ToString();
                    }
                    else
                    {
                        label9.Text = "Welcome, Student";
                    }
                }
            }
        }
        private void ShowPanel(Panel selectedPanel)
        {
            overviewpanel.Visible = false;
            requestfeedpanel.Visible = false;
            acceptedrequestpanel.Visible = false;
            myprofilepanel.Visible = false;
            

            selectedPanel.Visible = true;
            selectedPanel.BringToFront();
        }
        private void FillRequestFeedDataGridView()
        {
            string query = @"SELECT 
                RequestId,
                StudentId,
                ISNULL(CAST(ATutorId AS NVARCHAR(50)), 'Unassigned') AS ATutorId,
                Subject,
                Topic,
                PreferedDate,
                FORMAT(CAST(PreferedTime AS DATETIME), 'hh:mm tt') AS PreferedTime,
                Status,
                PDescription
              FROM Request
             WHERE StudentId <> @TutorId
                    AND ATutorId IS NULL
                    AND Status = 'Pending'";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@TutorId", tutorId);
                        con.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            dataGridView1.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowPanel(requestfeedpanel);
             FillRequestFeedDataGridView();

        }

        private void button7_Click(object sender, EventArgs e)
        {
           
            string idText = textBox1.Text.Trim();

            if (!int.TryParse(idText, out int requestId))
            {
                MessageBox.Show("Please enter a valid Request ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"SELECT 
                RequestId,
                StudentId,
                ISNULL(CAST(ATutorId AS NVARCHAR(50)), 'Unassigned') AS ATutorId,
                Subject,
                Topic,
                PreferedDate,
                FORMAT(CAST(PreferedTime AS DATETIME), 'hh:mm tt') AS PreferedTime,
                Status,
                PDescription
             FROM Request
              WHERE RequestId = @RequestId
               AND StudentId <> @TutorId
                AND ATutorId IS NULL
                AND Status = 'Pending'";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@RequestId", requestId);
                        command.Parameters.AddWithValue("@TutorId", tutorId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            dataGridView1.DataSource = dataTable;

                            if (dataTable.Rows.Count == 0)
                            {
                                MessageBox.Show("No matching request found.", "Search Result",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
           
            string idText = textBox1.Text.Trim();

            if (!int.TryParse(idText, out int requestId))
            {
                MessageBox.Show("Please enter a valid Request ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to accept this request?",
                "Confirm Accept",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    
                    string updateQuery = @"UPDATE Request
                       SET ATutorId = @TutorId,
                           Status = 'Accepted'
                       WHERE RequestId = @RequestId
                         AND StudentId <> @TutorId
                         AND ATutorId IS NULL
                         AND Status = 'Pending'";

                    int rowsAffected;

                    using (SqlCommand cmd = new SqlCommand(updateQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@TutorId", tutorId);
                        cmd.Parameters.AddWithValue("@RequestId", requestId);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    if (rowsAffected > 0)
                    {
                        transaction.Commit();

                        MessageBox.Show("Request accepted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        textBox1.Clear();
                        FillRequestFeedDataGridView();
                        FillTutorSessionsDataGridView();
                    }
                    else
                    {
                        transaction.Rollback();

                        MessageBox.Show("This request cannot be accepted. It may not exist, or it is already accepted by another tutor.",
                            "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show("Accept failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void FillAcceptedRequestDataGridView()
        {
            string query = @"SELECT 
                RequestId,
                StudentId,
                ATutorId,
                Subject,
                Topic,
                PreferedDate,
                FORMAT(CAST(PreferedTime AS DATETIME), 'hh:mm tt') AS PreferedTime,
                Status,
                PDescription
              FROM Request
             WHERE StudentId <> @TutorId
                    AND ATutorId =  @TutorId
                    AND Status = 'Accepted'";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@TutorId", tutorId);
                        con.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            dataGridView2.DataSource = dataTable;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            ShowPanel(acceptedrequestpanel);
            FillAcceptedRequestDataGridView();
        }

        private void button10_Click(object sender, EventArgs e)
        {

        }
        private void loadProfileData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT Student.Name, Student.Email, Student.StudentId,
                       Tutors.CGPA, Tutors.NID
                FROM Student
                INNER JOIN Tutors
                ON Student.StudentId = Tutors.StudentId
                WHERE Student.StudentId = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", tutorId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                textBox4.Text = reader["StudentId"].ToString();
                                textBox3.Text = reader["Name"].ToString();
                                textBox6.Text = reader["Email"].ToString();
                                textBox5.Text = reader["CGPA"] == DBNull.Value
                                    ? ""
                                    : reader["CGPA"].ToString();

                                textBox7.Text = reader["NID"] == DBNull.Value
                                    ? ""
                                    : reader["NID"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Tutor profile not found!");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowPanel(myprofilepanel);
            loadProfileData();

        }
        private void FillTutorSessionsDataGridView()
        {
            string query = @"SELECT 
            r.RequestId,
            s.Name AS [Student Name],
            r.Subject, 
            r.Topic,
                        FORMAT(r.PreferedDate, 'dd MMM yyyy') AS [Date],
                        FORMAT(CAST(r.PreferedTime AS DATETIME), 'hh:mm tt') AS [Time]
                        FROM Request r
                    INNER JOIN Student s ON r.StudentId = s.StudentId
                    WHERE r.ATutorId = @TutorId
                    AND r.Status = 'Accepted'
                    AND CAST(r.PreferedDate AS DATETIME) + CAST(r.PreferedTime AS DATETIME) > GETDATE()
                        ORDER BY r.PreferedDate, r.PreferedTime";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, con))
                {
                    command.Parameters.AddWithValue("@TutorId", tutorId);
                    con.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable dataTable = new DataTable();
                        dataTable.Load(reader);
                        dataGridView3.DataSource = dataTable;
                    }
                }
            }
        }
        private void LoadTutorRequestCounts()
        {
            string query = @"SELECT
            (SELECT COUNT(*) 
             FROM Request 
             WHERE ATutorId = @TutorId 
               AND Status = 'Accepted') AS AcceptedCount,
            (SELECT COUNT(*) 
             FROM Request 
             WHERE StudentId <> @TutorId 
               AND ATutorId IS NULL 
               AND Status = 'Pending') AS PendingCount";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@TutorId", tutorId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                label31.Text = reader["AcceptedCount"].ToString();
                                label33.Text = reader["PendingCount"].ToString();
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ShowPanel(overviewpanel);
            FillTutorSessionsDataGridView();
            FillAcceptedRequestDataGridView();
            LoadTutorRequestCounts();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Signin signinForm = new Signin();
            signinForm.Show();
        }

        private void myprofilepanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            string idText = textBox2.Text.Trim();

            if (!int.TryParse(idText, out int requestId))
            {
                MessageBox.Show("Please enter a valid Request ID.");
                return;
            }

            dataGridView2.ClearSelection();

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow) continue;

                if (Convert.ToInt32(row.Cells["RequestId"].Value) == requestId)
                {
                    row.Selected = true;
                    dataGridView2.CurrentCell = row.Cells[0];

                    MessageBox.Show("Request selected successfully!");
                    return;
                }
            }

            MessageBox.Show("Request ID not found in your accepted requests.");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string idText = textBox2.Text.Trim();

            if (!int.TryParse(idText, out int requestId))
            {
                MessageBox.Show("Please enter a valid Request ID.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this request?",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            string query = @"
                        UPDATE Request
                            SET ATutorId = NULL,
                                Status = 'Pending'
                            WHERE RequestId = @RequestId
                            AND ATutorId = @TutorId
                            AND Status = 'Accepted'";

            try
            {
                using (SqlConnection connection =
                       new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd =
                           new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@RequestId", requestId);
                        cmd.Parameters.AddWithValue("@TutorId", tutorId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show(
                                "Request cancelled successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            textBox2.Clear();

                            FillAcceptedRequestDataGridView();
                            FillTutorSessionsDataGridView();
                            FillRequestFeedDataGridView();
                            LoadTutorRequestCounts();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Request not found or already cancelled."
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
    }
    

