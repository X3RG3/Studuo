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
    public partial class ForgotPassword : Form
    {
        private readonly string connectionString =
          "data source=X3RGE\\SQLEXPRESS; database=PP; integrated security=SSPI";

        public ForgotPassword()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string id = textBox1.Text.Trim();
            string email = textBox2.Text.Trim();
            string universityId = textBox3.Text.Trim();
            DateTime dob = dateTimePicker1.Value.Date;
            if (id == "" || email == "" || universityId == "")
            {
                MessageBox.Show("Please fill in all fields.", "Missing information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            const string sql =
            @"SELECT Password
                  FROM Student
                  WHERE StudentId = @id
                    AND Email = @email
                    AND DOB = @dob
                    AND UID = @uniId";
            

            try
            {
                using (var con = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(sql, con))
                {
                    
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.Add("@dob", SqlDbType.Date).Value = dob;
                    cmd.Parameters.AddWithValue("@uniId", universityId);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        MessageBox.Show("Your password is: " + result.ToString(),
                            "Password found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("No account matches the information you entered.",
                            "Not found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

    
