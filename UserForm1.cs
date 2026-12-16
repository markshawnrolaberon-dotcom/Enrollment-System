using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace studentenrollment
{
    public partial class UserForm1 : Form
    {
        public UserForm1()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string fname = txtfn.Text;
            string address = txtaddress.Text;
            string date = txtdate.Text;
            string place = txtplace.Text;
            string contact = txtcontact.Text;
            string gender = txtgender.Text;
            string status = txtstatus.Text;
            string cship = txtcship.Text;
            string elem = txtelem.Text;
            string jhs = txtjhs.Text;
            string shs = txtshs.Text;
            string yr1 = txtyr1.Text;
            string yr2 = txtyr2.Text;
            string yr3 = txtyr3.Text;

            if (fname == "" || address == "" || date == "" || place == "" || contact == "" || gender == "" ||
                status == "" || cship == "" || elem == "" || jhs == "" || shs == "" || yr1 == "" || yr2 == "" || yr3 == "")
            {
                MessageBox.Show("Please fill in all required information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                StudentData.FullName = txtfn.Text;
                StudentData.Address = txtaddress.Text;
                StudentData.BirthDate = txtdate.Text;
                StudentData.BirthPlace = txtplace.Text;
                StudentData.Contact = txtcontact.Text;
                StudentData.Gender = txtgender.Text;
                StudentData.Status = txtstatus.Text;
                StudentData.Citizenship = txtcship.Text;
                StudentData.Elementary = txtelem.Text;
                StudentData.JuniorHigh = txtjhs.Text;
                StudentData.SeniorHigh = txtshs.Text;
                StudentData.ElementaryYear = txtyr1.Text;
                StudentData.JuniorYear = txtyr2.Text;
                StudentData.SeniorYear = txtyr3.Text;

                MessageBox.Show("Submitted Successful", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UserForm2 form = new UserForm2();
                form.Show();
                this.Hide();
            }
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to LOGOUT?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }

        private void UserForm1_Load(object sender, EventArgs e)
        {

        }
    }

}

