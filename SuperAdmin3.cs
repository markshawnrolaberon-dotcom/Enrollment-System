using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace studentenrollment
{
    public partial class SuperAdmin3 : Form
    {
        public SuperAdmin3()
        {
            InitializeComponent();
        }

        private void btnDB_Click(object sender, EventArgs e)
        {
            SuperAdmin1 dashboard = new SuperAdmin1();
            dashboard.Show();
            this.Hide();
        }

        private void btnStudinfo_Click(object sender, EventArgs e)
        {
            SuperAdmin2 studinfo = new SuperAdmin2();
            studinfo.Show();
            this.Hide();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Do you want to LOGOUT?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }

        private void superadmin3_Load(object sender, EventArgs e)
        {
            LoadSlots();
            LoadCounts();
        }

        private void LoadSlots()
        {
            string constr = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();


                string query = "select * from courseslot";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader read = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(read);
                dgv.DataSource = dt;
                dgv.ReadOnly = true;
                dgv.Columns["No"].Width = 50;
                dgv.Columns["Course"].Width = 700;
                dgv.Columns["Total_Slot"].Width = 100;
                dgv.Columns["Avail_SLot"].Width = 100;

            }
        }

        private void LoadCounts()
        {
            string constr = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();

                string query1 = "select count(*) from courseslot";
                MySqlCommand cmd1 = new MySqlCommand(query1, con);
                lbltotal.Text = cmd1.ExecuteScalar().ToString();

                string query2 = "select ifnull(sum(Total_Slot), 0) from courseslot";
                MySqlCommand cmd2 = new MySqlCommand(query2, con);
                lblTslot.Text = cmd2.ExecuteScalar().ToString();

                string query3 = "select ifnull(sum(Avail_Slot), 0)  from courseslot";
                MySqlCommand cmd3 = new MySqlCommand(query3, con);
                lblAslot.Text = cmd3.ExecuteScalar().ToString();

                con.Close();
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Editing Mode", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);

            dgv.ReadOnly = false;
            dgv.Columns["Avail_Slot"].ReadOnly = false;
            dgv.Columns["No"].ReadOnly = true;
            dgv.Columns["Course"].ReadOnly = true;
            dgv.Columns["Total_Slot"].ReadOnly = true;

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            dgv.EndEdit();
            string constr = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    string query = "update courseslot set Avail_Slot = @avail where No = @no";
                    MySqlCommand cmd = new MySqlCommand(query, con); 
                    cmd.Parameters.AddWithValue("@avail", row.Cells["Avail_Slot"].Value);
                    cmd.Parameters.AddWithValue("@no", row.Cells["No"].Value);
                    cmd.ExecuteNonQuery();
                }
                con.Close();

                MessageBox.Show("Slot Updated", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadSlots();
                LoadCounts();
            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
