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
    public partial class frmUserGoal : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Fitness.mdf;Integrated Security=True");


        public frmUserGoal()
        {
            InitializeComponent();
        }

        private void frmUserGoal_Load(object sender, EventArgs e)
        {
            pnlData.Visible = false;
            FillData();
        }


        private void FillData()  // viewing data in gridview from database
        {
            SqlCommand cmd = new SqlCommand("Select * from tblUserGoals", conn);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            gv.AutoGenerateColumns = false;

            gv.Columns[0].DataPropertyName = "GoalID";
            gv.Columns[1].DataPropertyName = "UserID";
            gv.Columns[2].DataPropertyName = "GoalCalories";



            gv.DataSource = dt;
            gv.AllowUserToAddRows = false;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();

            if (txtCalories.Text.Trim().Length == 0)
            {
                sb.AppendLine("Please Enter Calories");
            }

            if (sb.ToString() != String.Empty)
            {
                MessageBox.Show(sb.ToString());
                return;
            }

            if (btnInsert.Text == "Insert")
            {

                //Data Insert Here
                SqlCommand cmd = new SqlCommand("INSERT INTO tblUSerGoals VALUES (@User, @Calories)", conn);
                cmd.Parameters.AddWithValue("@User", UserInfo.Id);
                cmd.Parameters.AddWithValue("@Calories", txtCalories.Text);

                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();

                if (result != 0)
                {
                    FillData();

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
                //Update Code Here
                SqlCommand cmd = new SqlCommand("UPDATE tblUSerGoals Set GoalCalories = @GoalCalories Where GoalId=@ID", conn);
                cmd.Parameters.AddWithValue("@GoalCalories", txtCalories.Text);
                
                cmd.Parameters.AddWithValue("@ID", txtID.Text);

                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();

                if (result != 0)
                {
                    FillData();

                    ClearForm();

                    MessageBox.Show("Data Updated Sucessfully");
                }
                else
                {
                    MessageBox.Show("Unexpected Error, Please Check");
                }


            }

        }

        private void ClearForm()
        {
            txtID.Clear();
            txtCalories.Clear();

            btnInsert.Text = "Insert";
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            pnlData.Visible = false;
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            pnlData.Visible = true;
        }

        private void txtSearchUGI_TextChanged(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("Select * From tblUSerGoals WHERE (GoalId) LIKE '%" + txtSearchUGI.Text + "%'", conn);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gv.AutoGenerateColumns = false;

                gv.Columns[0].DataPropertyName = "GoalId";
                gv.Columns[1].DataPropertyName = "UserID";
                gv.Columns[2].DataPropertyName = "GoalCalories";
            conn.Close();

        }

        private void gv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                switch (e.ColumnIndex)
                {
                    case 3:
                        pnlData.Visible = true;
                        btnInsert.Text = "Update";

                        String id = gv.Rows[e.RowIndex].Cells[0].Value.ToString();
                        int idn = Int32.Parse(id);
                        txtID.Text = id;

                        SqlCommand cmd1 = new SqlCommand("Select * from tblUserGoals where GoalId=" + idn, conn);
                        conn.Open();
                        SqlDataReader rd = cmd1.ExecuteReader();
                        if (rd.Read())
                        {
                            txtCalories.Text = rd.GetValue(2).ToString();
                        }
                        conn.Close();
                        break;

                    case 4:
                        String idd = gv.Rows[e.RowIndex].Cells[0].Value.ToString();
                        int iddel = Int32.Parse(idd);

                        DialogResult dialog = MessageBox.Show("Are you sure about deleting the record?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialog == DialogResult.Yes)
                        {
                            SqlCommand cmd2 = new SqlCommand("DELETE FROM tblUserGoals where GoalId=" + iddel, conn);
                            conn.Open();
                            int result = cmd2.ExecuteNonQuery();
                            conn.Close();

                            if (result != 0)
                            {
                                FillData();
                                MessageBox.Show("Data deleted Successfully");
                            }
                            else
                            {
                                MessageBox.Show("Data could not be deleted");
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

    }

}

