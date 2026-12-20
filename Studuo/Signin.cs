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
    public partial class Signin : Form
    {
        public Signin()
        {
            InitializeComponent();
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userId = textBox1.Text.Trim();
            string userPassword = textBox2.Text;

            if (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked)
            {
                MessageBox.Show("Please select a login type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(userPassword))
            {
                MessageBox.Show("Please enter both Id and Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (string.IsNullOrWhiteSpace(userPassword))
            {
                MessageBox.Show("Please enter your Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (string.IsNullOrWhiteSpace(userId))
            {
                MessageBox.Show("Please enter your Id.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (!int.TryParse(userId, out int id))
            {
                MessageBox.Show("Id must be a number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            if (radioButton1.Checked)        
            {
                query = @"SELECT COUNT(*) FROM Student
                        WHERE StudentId = @Id
                        AND Password COLLATE SQL_Latin1_General_CP1_CS_AS = @Password
                        ";
            }
            else if (radioButton2.Checked)     
            {
                query = @"SELECT COUNT(*) FROM Student S
                            INNER JOIN Tutors T ON T.StudentId = S.StudentId
                            WHERE S.StudentId = @Id
                            AND S.Password COLLATE SQL_Latin1_General_CP1_CS_AS = @Password
                            AND T.IsActive = 1";
            }
            else                               
            {
                query = @"SELECT COUNT(*) FROM Admins
                        WHERE AdminId = @Id
                        AND Password COLLATE SQL_Latin1_General_CP1_CS_AS = @Password
                        ";
            }

            string connectionString = "data source=X3RGE\\SQLEXPRESS; database=PP; integrated security=SSPI";

            try
            {
                int count;

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id); 
                    command.Parameters.AddWithValue("@Password", userPassword);

                    connection.Open();
                    count = (int)command.ExecuteScalar();
                }

                if (count == 0)
                {
                    MessageBox.Show("Invalid Id, Password or login type.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                
                Form dashboard;
                if (radioButton1.Checked) 
                { 
                    dashboard = new StudentDashboard(id);
                }
                    
                else if (radioButton2.Checked) 
                {
                    dashboard = new TutorDashboard(id);
                }


                else 
                {
                    dashboard = new AdminDashboard(id);
                }
                    

                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                dashboard.Show();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ForgotPassword fp = new ForgotPassword();
            fp.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            LeadingPage lp = new LeadingPage();
            lp.Show();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            button2.Visible = !radioButton3.Checked;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) { textBox2.UseSystemPasswordChar = false; }
            else { textBox2.UseSystemPasswordChar = true; }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
