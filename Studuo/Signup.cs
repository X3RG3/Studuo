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
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=X3RGE\\SQLEXPRESS;database=PP;integrated security=SSPI";

            string name = textBox1.Text.Trim();
            string uid = textBox2.Text.Trim();
            string department = textBox3.Text.Trim();
            string email = textBox4.Text.Trim();
            string password = textBox5.Text.Trim();

            string gender = "";
            if (radioButton1.Checked)
            {
                gender = radioButton1.Text;
            }
            else if (radioButton2.Checked)
            {
                gender = radioButton2.Text;
            }

            DateTime dob = dateTimePicker1.Value.Date;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(uid) ||
                string.IsNullOrWhiteSpace(department) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dob > DateTime.Today)
            {
                MessageBox.Show("Date of birth cannot be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;

                IF EXISTS (SELECT 1 FROM dbo.Student WHERE UId = @UId)
                BEGIN
                    ROLLBACK TRANSACTION;
                    SELECT -1;
                    RETURN;
                END

                IF EXISTS (SELECT 1 FROM dbo.Student WHERE Email = @Email)
                BEGIN
                    ROLLBACK TRANSACTION;
                    SELECT -2;
                    RETURN;
                END

                DECLARE @StudentId INT;

                SELECT @StudentId = ISNULL(MAX(StudentId), 100) + 1
                FROM dbo.Student WITH (UPDLOCK, HOLDLOCK);

                INSERT INTO dbo.Student
                (StudentId, UId, Name, Email, Gender, DOB, Password, Department, IsTutor, IsActive)
                VALUES
                (@StudentId, @UId, @Name, @Email, @Gender, @DOB, @Password, @Department, 0, 1);

                COMMIT TRANSACTION;

                SELECT @StudentId;";

            try
            {
                int studentId;

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UId", uid);
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Gender", gender);
                    command.Parameters.AddWithValue("@DOB", dob);
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@Department", department);

                    connection.Open();
                    studentId = Convert.ToInt32(command.ExecuteScalar());
                }

                if (studentId == -1)
                {
                    MessageBox.Show("This University ID is already registered!",
                        "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (studentId == -2)
                {
                    MessageBox.Show("This Email is already registered!",
                        "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (studentId > 0)
                {
                    MessageBox.Show("Account created successfully!\nYour Student ID is: " + studentId,
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    Signin si = new Signin();
                    si.Show();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            LeadingPage lp = new LeadingPage();
            lp.Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) { textBox5.UseSystemPasswordChar = false; }
            else { textBox5.UseSystemPasswordChar = true; }
        }
    }
}
