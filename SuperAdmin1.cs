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
    public partial class SuperAdmin1 : Form
    {
        public SuperAdmin1()
        {
            InitializeComponent();
        }

        private void superadmin_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadCounts();
        }

        private void LoadStudents()
        {
            string constr = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();
                string query = "select ID, Name, Course, Status from studentdata";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                dgv.DataSource = dt;
                dgv.Columns["ID"].Width = 55;
                dgv.Columns["Name"].Width = 350;
                dgv.Columns["Course"].Width = 350;
                dgv.Columns["Status"].Width = 125;

                con.Close();
            }
        }

        private void LoadCounts()
        {
            string constr = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();

                string query1 = "select count(*) from studentdata";
                MySqlCommand cmd1 = new MySqlCommand(query1, con);
                lbltotal.Text = cmd1.ExecuteScalar().ToString();

                string query2 = "select count(*) from studentdata where Status = 'Pending'";
                MySqlCommand cmd2 = new MySqlCommand(query2, con);
                lvlpen.Text = cmd2.ExecuteScalar().ToString();

                string query3 = "select count(*) from studentdata where Status = 'Accepted'";
                MySqlCommand cmd3 = new MySqlCommand(query3, con);
                lvlacc.Text = cmd3.ExecuteScalar().ToString();

                con.Close();
            }
        }
        private void btnStudinfo_Click(object sender, EventArgs e)
        {
            SuperAdmin2 studentinfo = new SuperAdmin2();
            studentinfo.Show();
            this.Hide();
        }

        private void btnslot_Click_1(object sender, EventArgs e)
        {
            SuperAdmin3 slot = new SuperAdmin3();
            slot.Show();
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

        private void btnview_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Please Select a Student", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                StudentData.SelectedID = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);

                SuperAdmin2 adform = new SuperAdmin2();
                adform.Show();
                this.Hide();
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Please Select a Student", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult dr = MessageBox.Show("Do you want to DELETE?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.No)
            {
                return;
            }

            int i = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);

            string constr = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();

                string query = "delete from studentdata where ID = @id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", i);
                cmd.ExecuteNonQuery();

                con.Close();
            }
            MessageBox.Show("Student Deleted", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStudents();
        }

        private void btnDB_Click(object sender, EventArgs e)
        {

        }
    }
}
