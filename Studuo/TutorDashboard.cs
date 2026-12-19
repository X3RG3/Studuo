using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Studuo
{
    public partial class TutorDashboard : Form
    {
        public TutorDashboard()
        {
            InitializeComponent();
        }
        int tutorId;
        public TutorDashboard(int tutorId)
        {
            InitializeComponent();
            this.tutorId = tutorId;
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

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
