using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace studentenrollment
{
    public partial class AdminForm2 : Form
    {
        public AdminForm2()
        {
            InitializeComponent();
        }
  
        private void btnDB_Click_1(object sender, EventArgs e)
        {
            AdminForm1 dashboard = new AdminForm1();
            dashboard.Show();
            this.Hide();
        }

        private void updateStatus(string newStatus)
        {        
            string constr = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();

                string query = "update studentdata set Status = @status where ID = @id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@id", StudentData.SelectedID);
                cmd.ExecuteNonQuery();

                con.Close();
            }
            MessageBox.Show("Student " + newStatus, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AdminForm1 adform = new AdminForm1();
            adform.Show();
            this.Hide();
        }
        private void btnAccept_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Do you want to ACCEPT this student?", "Accept", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                updateStatus("Accepted");
            }     
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Do you want to REJECT this student?", "Reject", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                updateStatus("Rejected");
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Do you want to LOGOUT?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }

        private void adminstudentinfo_Load(object sender, EventArgs e)
        {
            string constr = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constr);
            {
                con.Open();
                string query = "select * from studentdata where ID=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", StudentData.SelectedID);
                MySqlDataReader read = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Columns.Add("Field");
                dt.Columns.Add("Information");
                dgv.DataSource = dt;
                dgv.Columns["Field"].Width = 150;
                dgv.Columns["Information"].Width = 595;

                if (read.Read())
                {
                    dt.Rows.Add("Full Name:", read["Name"].ToString());
                    dt.Rows.Add("Address:", read["Address"].ToString());
                    dt.Rows.Add("Date of Birth:", read["BirthDate"].ToString());
                    dt.Rows.Add("Place of Birth:", read["BirthPlace"].ToString());
                    dt.Rows.Add("Contact No.:", read["Contact"].ToString());
                    dt.Rows.Add("Gender:", read["Gender"].ToString());
                    dt.Rows.Add("Civil Status:", read["Civil_Status"].ToString());
                    dt.Rows.Add("Citizenship:", read["Citizenship"].ToString());
                    dt.Rows.Add("Elementary:", read["Elementary"].ToString());
                    dt.Rows.Add("Elementary Year:", read["Elem_Graduated"].ToString());
                    dt.Rows.Add("Junior High:", read["JuniorHigh"].ToString());
                    dt.Rows.Add("Junior Year:", read["JHS_Graduated"].ToString());
                    dt.Rows.Add("Senior High:", read["SeniorHigh"].ToString());
                    dt.Rows.Add("Senior Year:", read["SHS_Graduated"].ToString());
                    dt.Rows.Add("Course:", read["Course"].ToString());
                    dt.Rows.Add("Requirements:", read["Requirements"].ToString());
                    con.Close();
                }
            }
        }
    }
}
