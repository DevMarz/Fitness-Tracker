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
    public partial class frmCalories : Form
    {
        SqlConnection conn = null;
        public frmCalories()
        {
            InitializeComponent();
            LoadActivities();
        }

        private void frmCalories_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Fitness.mdf;Integrated Security=True");
        }

        private void LoadActivities()
        {
            // Populate ComboBox with activity types
            cboActivity.Items.Add("Swimming");
            cboActivity.Items.Add("Cycling");
            cboActivity.Items.Add("Weightlifting");
            cboActivity.Items.Add("Yoga");
            cboActivity.Items.Add("Hiking");
            cboActivity.Items.Add("Running");

            // Set default selected item (optional)
            cboActivity.SelectedIndex = 0;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            double cal = GetCalories();
            if (cal > 0)
            {
                lblCalories.Text = $"Calories: {cal}";
                MessageBox.Show($"Calories burned: {cal}", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblCalories.Text = $"Calories: NaN";
            }



        }

        private double GetCalories()
        {
            // Input validations
            double weight = Double.Parse(txtWeight.Text), result = 1;
            int hr = Int32.Parse(txtHour.Text), min = Int32.Parse(txtMinute.Text);
            bool valid = true;

           

            // Input retrieval and validation
            if (!double.TryParse(txtWeight.Text, out weight) || weight <= 0)
            {
                MessageBox.Show("Please enter a valid weight.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                valid = false;
            }
            if (!int.TryParse(txtHour.Text, out hr) || hr <= 0)
            {
                MessageBox.Show("Please enter a valid number of hours.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                valid = false;
            }
            if (!int.TryParse(txtMinute.Text, out min) || min <= 0)
            {
                MessageBox.Show("Please enter a valid number of minutes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                valid = false;
            }
            if (!valid)
            {
                return 0; // early return if input is invalid
            }

            // Determine MET
            int eMinute = default, eHour = default;
            double met = default;
            if (valid)
            {
                eMinute = min; eHour = hr;
                min += hr * 60; // full in minutes
                if (cboActivity.SelectedIndex == 0) met = 2.3;
                else if (cboActivity.SelectedIndex == 1) met = 3.5;
                else if (cboActivity.SelectedIndex == 2) met = 4.8;
                else if (cboActivity.SelectedIndex == 3) met = 5.3;
                else if (cboActivity.SelectedIndex == 4) met = 5.5;
                else if (cboActivity.SelectedIndex == 5) met = 5.8;
                else if (cboActivity.SelectedIndex == 6) met = 6;
                else if (cboActivity.SelectedIndex == 7) met = 6;
                else if (cboActivity.SelectedIndex == 8) met = 7;
                else if (cboActivity.SelectedIndex == 9) met = 8;
                else if (cboActivity.SelectedIndex == 10) met = 8.3;
                else if (cboActivity.SelectedIndex == 1) met = 9.5;
                else MessageBox.Show("Could not calculate, something broke", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


            // Formula: Calories burned per minute (CPM) = Met x body weight in Kg x 3.5) 
            if (!met.Equals(default))
            {
                result = Math.Round(((met * weight * 3.5) / 200) * min, 2);

            }

            MessageBox.Show(result.ToString());
            return result;

        

        }
    }
}
