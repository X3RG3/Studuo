using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studuo
{
    public partial class StudentDashboard : Form
    {

        int studentId;
        string connectionString = "data source=X3RGE\\SQLEXPRESS; database=PP; integrated security=SSPI";



        public StudentDashboard()
        {
            InitializeComponent();

        }
        public StudentDashboard(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
            ShowPanel(overviewpanel);

            LoadStudentName();
            dateTimePicker3.Format = DateTimePickerFormat.Custom;
            dateTimePicker3.CustomFormat = "hh:mm tt";
            dateTimePicker3.ShowUpDown = true;
            FillUpcomingSessionsDataGridView();
            LoadRequestCounts();

        }

        private void ShowPanel(Panel selectedPanel)
        {
            overviewpanel.Visible = false;
            myrequestspanel.Visible = false;
            requestpanel.Visible = false;
            profilepanel.Visible = false;
            becometutorpanel.Visible = false;

            selectedPanel.Visible = true;
            selectedPanel.BringToFront();
        }

        private void LoadStudentName()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT Name FROM Student WHERE StudentID = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", studentId);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        label2.Text = "Welcome, " + result.ToString();
                    }
                    else
                    {
                        label2.Text = "Welcome, Student";
                    }
                }
            }
        }

        private void LoadRequestCounts()
        {
            string query = @"SELECT
            SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS PendingCount,
            SUM(CASE WHEN Status = 'Accepted' THEN 1 ELSE 0 END) AS AcceptedCount
        FROM Request
        WHERE StudentId = @StudentId";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@StudentId", studentId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int pending = reader["PendingCount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PendingCount"]);
                                int accepted = reader["AcceptedCount"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AcceptedCount"]);

                                label30.Text = pending.ToString();
                                label31.Text = accepted.ToString();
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
            LoadStudentName();
            FillUpcomingSessionsDataGridView();
            LoadRequestCounts();
        }
        private void FillUpcomingSessionsDataGridView()
        {
            string query = @"SELECT 
            s.Name AS [Tutor Name],
            r.Subject,
            r.Topic,
            FORMAT(r.PreferedDate, 'dd MMM yyyy') AS [Date],
            FORMAT(CAST(r.PreferedTime AS DATETIME), 'hh:mm tt') AS [Time]
                    FROM Request r
                    INNER JOIN Student s ON r.ATutorId = s.StudentId
                    WHERE r.StudentId = @StudentId
                    AND r.Status = 'Accepted'
                    AND CAST(r.PreferedDate AS DATETIME) + CAST(r.PreferedTime AS DATETIME) > GETDATE()
                    ORDER BY r.PreferedDate, r.PreferedTime";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, con))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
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

        private void button2_Click(object sender, EventArgs e)
        {
            ShowPanel(profilepanel);
            loadProfileData();


        }
        private void loadProfileData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Name, Email, StudentId,UId, DOB, Department FROM Student WHERE StudentID = @id";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", studentId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            textBox1.Text = reader["Name"].ToString();
                            textBox2.Text = reader["StudentID"].ToString();
                            textBox3.Text = reader["Email"].ToString();
                            textBox4.Text = reader["Department"].ToString();
                            textBox5.Text = reader["UID"].ToString();
                            dateTimePicker1.Value = Convert.ToDateTime(reader["DOB"]);
                        }
                    }
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Signin si = new Signin();
            si.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to update your profile details?",
            "Confirm Update",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }
            string connectionString = "data source=X3RGE\\SQLEXPRESS; database=PP; integrated security=SSPI";

            // Get values from textboxes
            string newName = textBox1.Text.Trim();
            string newUniversityID = textBox5.Text.Trim();
            string newEmail = textBox3.Text.Trim();
            string newDepartment = textBox4.Text.Trim();
            DateTime newDateOfBirth = dateTimePicker1.Value.Date;

            // Validation
            if (string.IsNullOrWhiteSpace(newName) ||
                string.IsNullOrWhiteSpace(newUniversityID) ||
                string.IsNullOrWhiteSpace(newEmail) ||
                string.IsNullOrWhiteSpace(newDepartment))
            {
                MessageBox.Show("All fields must be filled out.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // SQL Update Query
            string query = @"UPDATE Student
                 SET Name = @Name,
                     UId = @UId,
                     Email = @Email,
                     Department = @Department,
                     DOB = @DOB
                 WHERE StudentId = @StudentId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@Name", newName);
                    command.Parameters.AddWithValue("@UId", newUniversityID);
                    command.Parameters.AddWithValue("@Email", newEmail);
                    command.Parameters.AddWithValue("@Department", newDepartment);
                    command.Parameters.AddWithValue("@DOB", newDateOfBirth);

                    connection.Open();

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Profile updated successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        loadProfileData();
                        LoadStudentName();


                    }
                    else
                    {
                        MessageBox.Show("No record was updated.",
                            "Update Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowPanel(requestpanel);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=X3RGE\\SQLEXPRESS; database=PP; integrated security=SSPI";

            // Get values from textboxes
            string currentPassword = textBox8.Text.Trim();
            string newPassword = textBox7.Text.Trim();
            string confirmPassword = textBox6.Text.Trim();

            // Validation: Empty fields
            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill out all password fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Check if new password and confirm password match
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New password and confirm password do not match!",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Check current password
                string checkQuery = "SELECT Password FROM Student WHERE StudentID = @StudentID";

                using (SqlCommand command = new SqlCommand(checkQuery, connection))
                {
                    command.Parameters.AddWithValue("@StudentID", studentId);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value ||
                        result.ToString() != currentPassword)
                    {
                        MessageBox.Show("Current password is incorrect!",
                            "Authentication Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }
                }

                // Update password
                string updateQuery = "UPDATE Student SET Password = @NewPassword WHERE StudentID = @StudentID";

                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@NewPassword", newPassword);
                    command.Parameters.AddWithValue("@StudentID", studentId);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Password updated successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Clear password fields
                        textBox8.Clear();
                        textBox7.Clear();
                        textBox6.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Password update failed!",
                            "Update Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=X3RGE\\SQLEXPRESS;database=PP;integrated security=SSPI";

            // Get values from form
            string subject = textBox9.Text.Trim();
            string topic = textBox10.Text.Trim();
            string description = textBox11.Text.Trim();

            DateTime preferredDate = dateTimePicker2.Value.Date;
            TimeSpan preferredTime = dateTimePicker3.Value.TimeOfDay;

            // Validation
            if (string.IsNullOrWhiteSpace(subject) ||
                string.IsNullOrWhiteSpace(topic) ||
                string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show(
                    "Please fill out all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }



            // Date Validation
            if (preferredDate < DateTime.Today)
            {
                MessageBox.Show(
                    "Please select today or a future date.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (preferredTime < DateTime.Now.TimeOfDay && preferredDate == DateTime.Today)
            {
                MessageBox.Show(
                    "Please select a future time.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Confirmation Dialog
            DialogResult result = MessageBox.Show(
                "Are you sure you want to submit this request?",
                "Confirm Request",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                return;
            }


            string query = @"
                            SET XACT_ABORT ON;
                            BEGIN TRANSACTION;

                            DECLARE @RequestId INT;

                            SELECT @RequestId = ISNULL(MAX(RequestId), 1999) + 1
                            FROM dbo.Request WITH (UPDLOCK, HOLDLOCK);

                            INSERT INTO dbo.Request
                            (
                                RequestId,
                                StudentId,
                                ATutorId,
                                Subject,
                                Topic,
                                PreferedDate,
                                PreferedTime,
                                Status,
                                PDescription
                            )
                            VALUES
                            (
                                @RequestId,
                                @StudentId,
                                @ATutorId,
                                @Subject,
                                @Topic,
                                @PreferedDate,
                                @PreferedTime,
                                @Status,
                                @PDescription
                            );

                            COMMIT TRANSACTION;

                            SELECT @RequestId;
                        ";

            try
            {
                int requestId;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Parameters
                        command.Parameters.AddWithValue("@StudentId", studentId);
                        command.Parameters.AddWithValue("@ATutorId", DBNull.Value);
                        command.Parameters.AddWithValue("@Subject", subject);
                        command.Parameters.AddWithValue("@Topic", topic);
                        command.Parameters.AddWithValue("@PreferedDate", preferredDate);
                        command.Parameters.AddWithValue("@PreferedTime", preferredTime);
                        command.Parameters.AddWithValue("@Status", "Pending");
                        command.Parameters.AddWithValue("@PDescription", description);

                        connection.Open();

                        requestId = Convert.ToInt32(command.ExecuteScalar());
                    }
                }

                // Success
                if (requestId >= 2000)
                {
                    MessageBox.Show(
                        "Your request has been submitted successfully!\n\n" +
                        "Your Request ID is: " + requestId,
                        "Request Submitted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Clear form fields
                    textBox9.Clear();
                    textBox10.Clear();
                    textBox11.Clear();

                    dateTimePicker2.Value = DateTime.Today;
                    dateTimePicker3.Value = DateTime.Now;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            ShowPanel(becometutorpanel);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=X3RGE\\SQLEXPRESS;database=PP;integrated security=SSPI";

            // Get values from form
            string cgpaText = textBox12.Text.Trim();
            string nid = textBox13.Text.Trim();

            // Validation
            if (string.IsNullOrWhiteSpace(cgpaText) ||
                string.IsNullOrWhiteSpace(nid))
            {
                MessageBox.Show(
                    "Please fill out all required fields.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // CGPA Validation
            decimal cgpa;

            if (!decimal.TryParse(cgpaText, NumberStyles.Float,
                CultureInfo.CurrentCulture, out cgpa) ||
                cgpa < 0 || cgpa > 4)
            {
                MessageBox.Show(
                    "Please enter a valid CGPA between 0.00 and 4.00.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Round CGPA to 2 decimal places
            cgpa = Math.Round(cgpa, 2);

            // NID Validation
            if (nid.Length > 50)
            {
                MessageBox.Show(
                    "NID cannot exceed 50 characters.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Terms and Conditions Validation
            if (!radioButton1.Checked)
            {
                MessageBox.Show(
                    "You must agree to the Terms and Conditions to apply.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Confirmation Dialog
            DialogResult result = MessageBox.Show(
                "Are you sure you want to apply for Tutor?",
                "Confirm Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                return;
            }

            // SQL Query
            string query = @"
                        SET XACT_ABORT ON;
                        BEGIN TRANSACTION;

                        IF NOT EXISTS (SELECT 1 FROM Student WHERE StudentId = @StudentId)
                            THROW 50001, 'Student record not found.', 1;

                        IF EXISTS (SELECT 1 FROM Tutors WHERE StudentId = @StudentId)
                            THROW 50002, 'You are already a tutor.', 1;

                        IF EXISTS (SELECT 1 FROM TutorRequests WHERE StudentId = @StudentId AND Status = 'Pending')
                            THROW 50003, 'You already have a pending tutor application.', 1;

                        INSERT INTO TutorRequests (StudentId, Cgpa, Nid, Status)
                        VALUES (@StudentId, @Cgpa, @Nid, 'Pending');

                        DECLARE @NewId INT = SCOPE_IDENTITY();
                        COMMIT TRANSACTION;
                        SELECT @NewId;";

            try
            {
                int applicationId;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Parameters
                        command.Parameters.AddWithValue("@StudentId", studentId);
                        command.Parameters.AddWithValue("@Cgpa", cgpa);
                        command.Parameters.AddWithValue("@Nid", nid);

                        connection.Open();

                        applicationId = Convert.ToInt32(command.ExecuteScalar());
                    }
                }

                // Success Message
                if (applicationId > 0)
                {
                    MessageBox.Show(
                        "Your tutor application has been submitted!\n\nApplication ID: "
                        + applicationId
                        + "\nIt is pending admin approval.",
                        "Application Submitted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Clear form fields
                    textBox12.Clear();
                    textBox13.Clear();

                    radioButton1.Checked = false;
                    radioButton2.Checked = false;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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
             FROM Request
             WHERE StudentId = @StudentId";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, con))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    con.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);

                    dataGridView1.DataSource = dataTable;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowPanel(myrequestspanel);
            FillRequestDataGridView();

        }

        private void button11_Click(object sender, EventArgs e)
        {
            string searchValue = textBox14.Text.Trim();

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
             WHERE StudentId = @StudentId
               AND (
                    CAST(RequestId AS NVARCHAR(50)) LIKE @searchTerm
                    OR CAST(ATutorId AS NVARCHAR(50)) LIKE @searchTerm
                    OR Subject LIKE @searchTerm
                    OR Topic LIKE @searchTerm
                    OR Status LIKE @searchTerm
               )";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentId", studentId);
                        command.Parameters.AddWithValue("@searchTerm", "%" + searchValue + "%");

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Load(reader);

                            dataGridView1.DataSource = dataTable;

                            if (dataTable.Rows.Count == 0)
                            {
                                MessageBox.Show("No matching requests found.", "Search Result",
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

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {


            string idText = textBox14.Text.Trim();

            if (!int.TryParse(idText, out int requestId))
            {
                MessageBox.Show("Please enter a valid Request ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this request?",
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
                    string deleteQuery = @"DELETE FROM Request 
                                   WHERE RequestId = @RequestId 
                                   AND StudentId = @StudentId";

                    int rowsAffected;

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@RequestId", requestId);
                        cmd.Parameters.AddWithValue("@StudentId", studentId);

                        rowsAffected = cmd.ExecuteNonQuery();
                    }

                    if (rowsAffected > 0)
                    {
                        transaction.Commit();

                        MessageBox.Show("Request deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        textBox14.Clear();
                        FillRequestDataGridView();
                    }
                    else
                    {
                        transaction.Rollback();

                        MessageBox.Show("No request was found with this ID for your account.", "Not Found",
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
    }
}
