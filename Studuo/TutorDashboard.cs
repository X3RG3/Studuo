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
    }
}
