using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Data.SqlClient;

namespace _1001312_Marjan_FitnessTracker
{
    public partial class frmRegister : Form
    {
        SqlConnection conn = null;
        public frmRegister()
        {
            InitializeComponent();
            // Set the PasswordChar property
            txtPassword.PasswordChar = '*';
            txtConfirmPass.PasswordChar = '*';
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmLogin frm= new frmLogin();
            frm.ShowDialog();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Fitness.mdf;Integrated Security=True");
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();

            // Check if required fields are empty
            if (string.IsNullOrWhiteSpace(txtUserID.Text))
            {
                MessageBox.Show("Please enter your User ID.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("Please enter your Username.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmailAddress.Text))
            {
                MessageBox.Show("Please enter your Email Address.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter your Password.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtConfirmPass.Text))
            {
                MessageBox.Show("Please enter your Confirm Password.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate Username
            if (!Regex.IsMatch(txtUserName.Text.Trim(), @"^[a-zA-Z0-9]+$"))
            {
                sb.AppendLine("The username must contain only letters and numbers.");
            }

            // Validate Email
            try
            {
                new System.Net.Mail.MailAddress(txtEmailAddress.Text);
            }
            catch (FormatException)
            {
                sb.AppendLine("The email address entered is not valid.");
            }

            // Validate Password and Confirm Password match
            if (txtPassword.Text.Trim() != txtConfirmPass.Text.Trim())
            {
                sb.AppendLine("Password and Confirm Password do not match.");
            }

            // Validate Password length
            if (txtPassword.Text.Length != 12)
            {
                sb.AppendLine("The password must be exactly twelve (12) characters long.");
            }

            // Validate Password complexity
            var hasUpperChar = new Regex(@"[A-Z]+");
            var hasLowerChar = new Regex(@"[a-z]+");

            if (!hasUpperChar.IsMatch(txtPassword.Text.Trim()))
            {
                sb.AppendLine("The password must contain at least one uppercase letter.");
            }

            if (!hasLowerChar.IsMatch(txtPassword.Text.Trim()))
            {
                sb.AppendLine("The password must contain at least one lowercase letter.");
            }

            // Display all collected errors
            if (sb.Length > 0)
            {
                MessageBox.Show(sb.ToString(), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Insert data into database
            SqlCommand cmd = new SqlCommand("INSERT INTO tblUser (UserName, Email, Password) VALUES (@UName, @Email, @Pass)", conn);
            cmd.Parameters.AddWithValue("@UName", txtUserName.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmailAddress.Text);
            cmd.Parameters.AddWithValue("@Pass", txtPassword.Text);

            try
            {
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();

                if (result != 0)
                {
                    MessageBox.Show("Data Inserted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Unexpected error, please check.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {
           
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) || char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        }
    }

