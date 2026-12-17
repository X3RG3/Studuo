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

        }

        private void ShowPanel(Panel selectedPanel)
        {
            overviewpanel.Visible = false;
            myrequestspanel.Visible = false;
            requestpanel.Visible = false;
            profilepanel.Visible = false;
            feedbackpanel.Visible = false;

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


        private void button1_Click(object sender, EventArgs e)
        {
            ShowPanel(overviewpanel);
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

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowPanel(requestpanel);
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }
        //private void load
    }
}
