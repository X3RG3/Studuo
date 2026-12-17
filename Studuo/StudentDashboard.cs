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
    public partial class StudentDashboard : Form
    {
        
         int studentId;
       

        public StudentDashboard()
        {
            InitializeComponent(); 
            
        }
        public StudentDashboard(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
            
        }
        
    }
}
