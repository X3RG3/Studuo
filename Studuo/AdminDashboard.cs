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
            FillAdminSessionsDataGridView();
            LoadAdminCounts();
        }


        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void ShowPanel(Panel selectedPanel)
        {
            overviewpanel.Visible = false;
            managestudentspanel.Visible = false;
            managerequestpanel.Visible = false;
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
        private void FillAdminSessionsDataGridView()
        {
            string query = @"SELECT 
            r.RequestId,
            st.Name AS [Student Name],
            tu.Name AS [Tutor Name],
            r.Subject,
            r.Topic,
            FORMAT(r.PreferedDate, 'dd MMM yyyy') AS [Date],
            FORMAT(CAST(r.PreferedTime AS DATETIME), 'hh:mm tt') AS [Time]
        FROM Request r
        INNER JOIN Student st ON r.StudentId = st.StudentId
        INNER JOIN Student tu ON r.ATutorId = tu.StudentId
        WHERE r.Status = 'Accepted'
          AND CAST(r.PreferedDate AS DATETIME) + CAST(r.PreferedTime AS DATETIME) > GETDATE()
        ORDER BY r.PreferedDate, r.PreferedTime";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        con.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);
                            dataGridView5.DataSource = dataTable;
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

        private void LoadAdminCounts()
        {
            string query = @"SELECT
            (SELECT COUNT(*) FROM Student) AS TotalStudents,
            (SELECT COUNT(*) FROM Tutors) AS TotalTutors,
            (SELECT COUNT(*) 
             FROM Request 
             WHERE Status = 'Accepted'
               AND CAST(PreferedDate AS DATETIME) + CAST(PreferedTime AS DATETIME) > GETDATE()) AS UpcomingSessions,
            (SELECT COUNT(*) 
             FROM TutorRequests 
             WHERE Status = 'Pending') AS PendingTutorRequests";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                label15.Text = reader["TotalStudents"].ToString();
                                label16.Text = reader["TotalTutors"].ToString();
                                label17.Text = reader["UpcomingSessions"].ToString();
                                label19.Text = reader["PendingTutorRequests"].ToString();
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
            FillAdminSessionsDataGridView();
            LoadAdminCounts();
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
                    // 1) Make sure the student exists
                    using (SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Student WHERE StudentId = @Id", connection, transaction))
                    {
                        checkCmd.Parameters.AddWithValue("@Id", studentId);

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                        {
                            transaction.Rollback();
                            MessageBox.Show("No student was found with this ID.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // 2) Delete everything linked to this student, child tables first
                    string[] cleanupQueries =
                    {
                // requests this person was tutoring go back to the pending pool
                "UPDATE Request SET ATutorId = NULL, Status = 'Pending' WHERE ATutorId = @Id",

                // requests this person made as a student
                "DELETE FROM Request WHERE StudentId = @Id",

                // tutor application (pending/rejected)
                "DELETE FROM TutorRequests WHERE StudentId = @Id",

                // approved tutor profile
                "DELETE FROM Tutors WHERE StudentId = @Id"
            };

                    foreach (string sql in cleanupQueries)
                    {
                        using (SqlCommand cmd = new SqlCommand(sql, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Id", studentId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // 3) Finally delete the student
                    int rowsAffected;
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Student WHERE StudentId = @Id", connection, transaction))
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
                 ON T.StudentId = S.StudentId";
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
            string query = @"SELECT R.TutorRequestId, R.StudentId, S.UId, S.Name, S.Email,
                        S.Gender, S.DOB, R.Cgpa, R.Nid, R.Status, R.RequestDate
                 FROM TutorRequests R
                 INNER JOIN Student S ON R.StudentId = S.StudentId
                 WHERE R.Status = 'Pending'";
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
            string searchValue = textBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                    WHERE (
                            CAST(T.TutorId AS NVARCHAR(50)) LIKE @searchTerm
                                OR CAST(T.StudentId AS NVARCHAR(50)) LIKE @searchTerm
                                OR S.UId LIKE @searchTerm
                                OR S.Name LIKE @searchTerm
                                OR S.Email LIKE @searchTerm)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", "%" + searchValue + "%");

                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);

                    dataGridView2.DataSource = dataTable;

                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No matching tutors found.", "Search Result",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {   
            string idText = textBox2.Text.Trim();

            if (!int.TryParse(idText, out int tutorId))
            {
                MessageBox.Show("Please enter a valid Tutor ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this tutor profile?",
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
                    string deleteQuery = @"UPDATE Request SET ATutorId = NULL, Status = 'Pending'
                                           WHERE ATutorId = @TutorId AND Status IN ('Assigned','Accepted');
                                                UPDATE Student SET IsTutor = 0 
                                                WHERE StudentId = (SELECT StudentId FROM Tutors WHERE TutorId = @TutorId); 
                                                DELETE FROM Tutors WHERE TutorId = @TutorId;";

                    int rowsAffected;

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@TutorId", tutorId);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    if (rowsAffected > 0)
                    {
                        transaction.Commit();

                        MessageBox.Show("Tutor profile deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        textBox2.Clear();
                        FillTutorDataGridView();
                    }
                    else
                    {
                        transaction.Rollback();

                        MessageBox.Show("No tutor was found with this ID.", "Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void button11_Click(object sender, EventArgs e)
        {
            string idText = textBox3.Text.Trim();

            if (!int.TryParse(idText, out int requestId))
            {
                MessageBox.Show("Please enter a valid Request ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to accept this tutor application?",
                "Confirm Acceptance",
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
                    string acceptQuery = @"
                DECLARE @StudentId INT, @Cgpa DECIMAL(3,2), @Nid NVARCHAR(50);

                SELECT @StudentId = StudentId, @Cgpa = Cgpa, @Nid = Nid
                FROM TutorRequests
                WHERE TutorRequestId = @ReqId AND Status = 'Pending';

                IF @StudentId IS NULL
                    RETURN;

                INSERT INTO Tutors (TutorId, StudentId, Cgpa, Nid, IsActive)
                VALUES (@StudentId, @StudentId, @Cgpa, @Nid, 1);

                UPDATE Student SET IsTutor = 1 WHERE StudentId = @StudentId;

                DELETE FROM TutorRequests WHERE TutorRequestId = @ReqId;";

                    int rowsAffected;

                    using (SqlCommand cmd = new SqlCommand(acceptQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ReqId", requestId);
                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    if (rowsAffected > 0)
                    {
                        transaction.Commit();

                        MessageBox.Show("Tutor application accepted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        textBox3.Clear();
                        FillTutorDataGridView();
                        FillTutorDataGridView2();
                    }
                    else
                    {
                        transaction.Rollback();

                        MessageBox.Show("No pending application was found with this ID.", "Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show("Acceptance failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Signin signin = new Signin();
            signin.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string idText = textBox3.Text.Trim();

            if (!int.TryParse(idText, out int requestId))
            {
                MessageBox.Show("Please enter a valid Request ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to reject this tutor request?",
                "Confirm Rejection",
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
                    string deleteQuery = "UPDATE TutorRequests SET Status = 'Rejected' WHERE TutorRequestId = @ReqId AND Status = 'Pending'";

                    int rowsAffected;

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ReqId", requestId);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    if (rowsAffected > 0)
                    {
                        transaction.Commit();

                        MessageBox.Show("Tutor Rejected successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        textBox3.Clear();
                        FillTutorDataGridView2();
                    }
                    else
                    {
                        transaction.Rollback();

                        MessageBox.Show("No tutor request was found with this ID.", "Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show("Rejection failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FillRequestDataGridView()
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
             FROM Request";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, con))
                {
                    con.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);

                    dataGridView4.DataSource = dataTable;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowPanel(managerequestpanel);
            FillRequestDataGridView();

        }

        private void button13_Click(object sender, EventArgs e)
        {
            string searchValue = textBox4.Text.Trim();   
            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error",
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
             WHERE CAST(RequestId AS NVARCHAR(50)) LIKE @searchTerm
                OR CAST(StudentId AS NVARCHAR(50)) LIKE @searchTerm
                OR CAST(ATutorId AS NVARCHAR(50)) LIKE @searchTerm
                OR Subject LIKE @searchTerm
                OR Topic LIKE @searchTerm
                OR Status LIKE @searchTerm";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@searchTerm", "%" + searchValue + "%");

                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);

                    dataGridView4.DataSource = dataTable;

                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("No matching requests found.", "Search Result",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            
        
            string searchValue = textBox4.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string whereClause = @"WHERE CAST(RequestId AS NVARCHAR(50)) LIKE @searchTerm
                              OR CAST(StudentId AS NVARCHAR(50)) LIKE @searchTerm
                              OR CAST(ATutorId AS NVARCHAR(50)) LIKE @searchTerm
                              OR Subject LIKE @searchTerm
                              OR Topic LIKE @searchTerm
                              OR Status LIKE @searchTerm";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    
                    int matchCount;

                    using (SqlCommand countCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Request " + whereClause, connection, transaction))
                    {
                        countCmd.Parameters.AddWithValue("@searchTerm", "%" + searchValue + "%");
                        matchCount = Convert.ToInt32(countCmd.ExecuteScalar());
                    }

                    if (matchCount == 0)
                    {
                        transaction.Rollback();

                        MessageBox.Show("No matching requests found.", "Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                   
                    DialogResult result = MessageBox.Show(
                        matchCount + " request(s) will be permanently deleted. Are you sure?",
                        "Confirm Deletion",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result != DialogResult.Yes)
                    {
                        transaction.Rollback();
                        return;
                    }

                    
                    int rowsAffected;

                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Request " + whereClause, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@searchTerm", "%" + searchValue + "%");
                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show(rowsAffected + " request(s) deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBox4.Clear();
                    FillRequestDataGridView();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show("Delete failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }
    }
    }
    

