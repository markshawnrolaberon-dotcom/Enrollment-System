using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace studentenrollment
{
    public partial class UserForm4 : Form
    {
        public UserForm4()
        {
            InitializeComponent();
        }

      
        

        private void Form5_Load(object sender, EventArgs e)
        {
            lblfname.Text = StudentData.FullName;
            lbladdress.Text = StudentData.Address;
            lbldate.Text = StudentData.BirthDate;
            lblplace.Text = StudentData.BirthPlace;
            lblcontact.Text = StudentData.Contact;
            lblgender.Text = StudentData.Gender;
            lblstatus.Text = StudentData.Status;
            lblcship.Text = StudentData.Citizenship;
            lblelem.Text = StudentData.Elementary;
            lbljhs.Text = StudentData.JuniorHigh;
            lblshs.Text = StudentData.SeniorHigh;
            lblyr1.Text = StudentData.ElementaryYear;
            lblyr2.Text = StudentData.JuniorYear;
            lblyr3.Text = StudentData.SeniorYear;
            lblkors.Text = StudentData.Course;

            chkbirthcert.Checked = StudentData.BirthCert;
            chkdiploma.Checked = StudentData.Diploma;
            chkgoodmoral.Checked = StudentData.GoodMoral;
            chkgrades.Checked = StudentData.Grades;
            chk137.Checked = StudentData.Form137;
            chk138.Checked = StudentData.Form138;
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
    }
}
