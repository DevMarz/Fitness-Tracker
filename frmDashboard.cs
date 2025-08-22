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
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        private Form activeForm = null;

        private void openChildForm(Form childForm)
        {
            if (activeForm !=null) activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContainer.Controls.Add(childForm);
            pnlContainer.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            toolStripStatusLabelClock.Text = DateTime.Now.ToString("HH:mm:ss");
            toolStripStatusLabelMsg.Text = UserInfo.Username;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabelClock.Text = DateTime.Now.ToLongTimeString();
            toolStripStatusLabelMsg.Text = "Welcome" + UserInfo.Username;
        }

        private void btnActivity_Click(object sender, EventArgs e)
        {
            openChildForm(new frmActivities());
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            openChildForm(new frmHome());
        }

        private void btnUserGoal_Click(object sender, EventArgs e)
        {
            openChildForm (new frmUserGoal());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin frm = new frmLogin();
            frm.ShowDialog();
        }

        private void btnMonitor_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCalories_Click(object sender, EventArgs e)
        {
            openChildForm(new frmCalories());
        }
    }
}
