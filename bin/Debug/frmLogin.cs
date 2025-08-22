using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace _1001312_Marjan_FitnessTracker
{
    public partial class frmLogin : Form
    {
        SqlConnection conn = null;
        public frmLogin()
        {
            InitializeComponent();
            // Set the PasswordChar property
            txtPass.PasswordChar = '*';
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Fitness.mdf;Integrated Security=True");

        }

        private int attemptCount = 0; // Ensure this is declared at the class level

        private void btnLogin_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Check for empty fields and display separate message boxes
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter your Username.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your Password.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Assuming conn is your SqlConnection initialized elsewhere and opened
                string query = "SELECT * FROM tblUser WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    string storedPassword = dt.Rows[0]["Password"].ToString();
                    if (storedPassword == password)
                    {
                        UserInfo.Id = Int32.Parse(dt.Rows[0]["Id"].ToString());
                        UserInfo.Username = dt.Rows[0]["Username"].ToString();

                        this.Hide();
                        frmDashboard frm = new frmDashboard();
                        frm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Wrong Password.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        attemptCount++;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Username.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    attemptCount++;
                }

                // Disable login attempts after 3 failed attempts
                if (attemptCount >= 3)
                {
                    txtUser.Enabled = false;
                    txtPass.Enabled = false;
                    btnLogin.Enabled = false;
                    lblMessage.Text = "You have been temporarily blocked for too many login attempts, Try again later";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to connect with the database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmRegister frm = new frmRegister();
            frm.ShowDialog();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMessage_Click(object sender, EventArgs e)
        {

        }
    }
}
