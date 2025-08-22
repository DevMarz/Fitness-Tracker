using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1001312_Marjan_FitnessTracker
{
    public partial class frmMonitorProgress : Form
    {
        private int goal;
        private int burned;

        public frmMonitorProgress()
        {
            InitializeComponent();
        }

        private void btnMonitor_Click(object sender, EventArgs e)
        {
            // Validate and get the goal from TextBox1
            if (!int.TryParse(txtSetGoal.Text, out goal) || goal <= 0)
            {
                MessageBox.Show("Please enter a valid positive integer for the goal.");
                return;
            }

            // Validate and get the burned amount from TextBox2
            if (!int.TryParse(txtBurn.Text, out burned) || burned < 0)
            {
                MessageBox.Show("Please enter a valid non-negative integer for the burned amount.");
                return;
            }

            // Display progress
            if (burned >= goal)
            {
                MessageBox.Show($"Congratulations! You have achieved your goal of {goal}.");
            }
            else
            {
                MessageBox.Show($"You have burned {burned}. Keep going! Your goal is {goal}.");
            }
        }

        private void frmMonitorProgresscs_Load(object sender, EventArgs e)
        {

        }
    }
}
