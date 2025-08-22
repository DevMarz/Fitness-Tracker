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
    
    public partial class frmActivities : Form
    {
        SqlConnection conn = null;

        public frmActivities()
        {
            InitializeComponent();
        }

        private void frmActivities_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Fitness.mdf;Integrated Security=True");
            LoadActivityType();

            pnlData.Visible = false;
            FillData();
            cboActivity.SelectedIndex = 0;
        }

        private void LoadActivityType()
        {
            cboActivity.Items.Add("Cycling");
            cboActivity.Items.Add("Swimming");
            cboActivity.Items.Add("Weightlifting");
            cboActivity.Items.Add("Yoga");
            cboActivity.Items.Add("Hiking");
            cboActivity.Items.Add("Running");
        }

        private void FillData()
        {
            SqlCommand cmd = new SqlCommand("Select * from tblActivities", conn);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            gv.AutoGenerateColumns = false;
            gv.Columns[0].DataPropertyName = "ActivityID";
            gv.Columns[1].DataPropertyName = "UserID";
            gv.Columns[2].DataPropertyName = "ActivityType";
            gv.Columns[3].DataPropertyName = "Duration";
            gv.Columns[4].DataPropertyName = "Distance";
            gv.Columns[5].DataPropertyName = "Calories";
            gv.Columns[6].DataPropertyName = "Sets";
            gv.Columns[7].DataPropertyName = "Repetitions";
            gv.Columns[8].DataPropertyName = "PosesCompleted";
            gv.Columns[9].DataPropertyName = "ElevatedGain";
            gv.Columns[10].DataPropertyName = "ActivityDate";

            gv.DataSource = dt;
            gv.AllowUserToAddRows = false;
        }

        private void ClearForm()
        {
            txtID.Clear();
            txtDuration.Clear();
            txtDistance.Clear();
            txtSets.Clear();
            txtRepetitions.Clear();
            txtPosesCompletion.Clear();
            txtElevationGain.Clear();
           
            cboActivity.SelectedIndex = 0;

            btnInsert.Text = "Insert";

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();

            if (txtDuration.Text.Trim().Length ==0)
            {
                sb.AppendLine("Please Enter Duration");
            }

            if (txtDistance.Text.Trim().Length == 0) 
            {
                sb.AppendLine("Please Enter Distance");
            }

            if (txtCalories.Text.Trim().Length == 0)
            {
                sb.AppendLine("Please Enter Calories");
            }

            if (txtSets.Text.Trim().Length == 0)
            {
                sb.AppendLine("Please Enter Sets");
            }

            if (txtRepetitions.Text.Trim().Length == 0)
            {
                sb.AppendLine("Please Enter Repetitions");
            }

            if (txtPosesCompletion.Text.Trim().Length == 0)
            {
                sb.AppendLine("Please Enter Poses Completion");
            }

            if (txtElevationGain.Text.Trim().Length == 0)
            {
                sb.AppendLine("Please Enter Elevation Gain");
            }

            if (cboActivity.SelectedIndex == 0)
            {
                sb.AppendLine("Please Enter Activity");
            }

            if (sb.ToString() != String.Empty)
            {
                MessageBox.Show(sb.ToString());
                return;
            }
            // Data Insert Here
            if (btnInsert.Text == "Insert")
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO tblActivities VALUES (@User, @aType, @Duration, @Distance, @Calories, @Sets, @Repetitions, @PosesCompletion, @ElevationGain, @ActivityDate)", conn);
                cmd.Parameters.AddWithValue("@User", UserInfo.Id);
                cmd.Parameters.AddWithValue("@aType", cboActivity.Text);
                cmd.Parameters.AddWithValue("@Duration", txtDuration.Text);
                cmd.Parameters.AddWithValue("@Distance", txtDistance.Text);
                cmd.Parameters.AddWithValue("@Calories", txtCalories.Text);
                cmd.Parameters.AddWithValue("@Sets", txtSets.Text);
                cmd.Parameters.AddWithValue("@Repetitions", txtRepetitions.Text);
                cmd.Parameters.AddWithValue("@PosesCompletion", txtPosesCompletion.Text);
                cmd.Parameters.AddWithValue("@ElevationGain", txtElevationGain.Text);
                cmd.Parameters.AddWithValue("@ActivityDate", ddActivityDate.Text);

                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();

                if (result != 0)
                {
                    FillData();
                    pnlData.Visible = false;
                    ClearForm();
                    MessageBox.Show("Data Inserted Successfully");
                }

                else
                {
                    MessageBox.Show("Unexpected Error, Please Check");
                }

            }
            else 
            { 

                //Data Update Here

                // Data Update Here
                SqlCommand cmd = new SqlCommand("UPDATE tblActivities SET ActivityType=@ActivityType, Duration=@Duration,Distance=@Distance, Calories=@Calories WHERE ActivityId=@ActivityId", conn);
                
                cmd.Parameters.AddWithValue("@ActivityType", cboActivity.Text);
                cmd.Parameters.AddWithValue("@Duration", txtDuration.Text);
                cmd.Parameters.AddWithValue("@Distance", txtDistance.Text);
                cmd.Parameters.AddWithValue("@Calories", txtCalories.Text);
                cmd.Parameters.AddWithValue("@ActivityId", txtID.Text);
                


                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();

                if (result != 0)
                {
                    FillData();
                    pnlData.Visible = false;
                    ClearForm();
                    MessageBox.Show("Data Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Unexpected Error, Please Check!");
                }
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            pnlData.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlData.Visible = true;
        }

        private void gv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                switch (e. ColumnIndex)
                {
                    case 11:
                        pnlData.Visible = true;
                        btnInsert.Text = "Update";

                        String id = gv.Rows[e.RowIndex].Cells[0].Value.ToString();
                        int idn = Int32.Parse(id);

                        SqlCommand cmd1 = new SqlCommand("Select * from tblActivities where ActivityID=" + idn,conn);
                        conn.Open();
                        SqlDataReader rd = cmd1.ExecuteReader();
                        if (rd.Read())

                        {
                            txtID.Text = id;
                            cboActivity.Text = rd.GetValue(2).ToString();
                            txtDuration.Text = rd.GetValue(3).ToString();
                            txtDistance.Text = rd.GetValue(4).ToString();
                            txtCalories.Text = rd.GetValue(5).ToString();
                            txtSets.Text = rd.GetValue(6).ToString();
                            txtPosesCompletion.Text = rd.GetValue(7).ToString();
                            txtRepetitions.Text = rd.GetValue(8).ToString();
                            txtElevationGain.Text = rd.GetValue(9).ToString();
                            ddActivityDate.Text = rd.GetValue(10).ToString();

                        }
                        conn.Close();
                        break;

                    case 12:
                        String idd = gv.Rows[e.RowIndex].Cells[0].Value.ToString();

                        int iddel = Int32.Parse(idd);

                        DialogResult dialog = MessageBox.Show("Are you sure you want to delete this record?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialog == DialogResult.Yes)
                        {
                            SqlCommand cmd2 = new SqlCommand("Delete tblActivities where ActivityID=" + iddel, conn);
                            conn.Open();
                            int result = cmd2.ExecuteNonQuery();
                            conn.Close();

                            if (result != 0)
                            {
                                FillData();
                                MessageBox.Show("Data Deleted Successfully");
                            }

                             else
                            {
                                MessageBox.Show("Data Not Deleted Successfully");

                            }
                                    

                        };
                        break;
                    default:
                        break;
                }
            }
            catch (Exception)
            {

                
            }
        }

        private void cboActivity_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            conn.Open();
                SqlCommand cmd = new SqlCommand("Select * From tblActivities WHERE (ActivityType) LIKE '%"+ txtSearch.Text +"%'", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gv.AutoGenerateColumns = false;

                gv.Columns[0].DataPropertyName = "ActivityID";
                gv.Columns[1].DataPropertyName = "UserID";
                gv.Columns[2].DataPropertyName = "ActivityType";
                gv.Columns[3].DataPropertyName = "Duration";
                gv.Columns[4].DataPropertyName = "Distance";
                gv.Columns[5].DataPropertyName = "Calories";
                gv.Columns[6].DataPropertyName = "Sets";
                gv.Columns[7].DataPropertyName = "Repetition";
                gv.Columns[8].DataPropertyName = "PosesCompleted";
                gv.Columns[9].DataPropertyName = "ElevationGain";
                gv.Columns[10].DataPropertyName = "ActivityDate";

                gv.DataSource = dt;
            conn.Close();   
        }
    }
}
