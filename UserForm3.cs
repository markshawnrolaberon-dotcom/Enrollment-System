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
    public partial class UserForm3 : Form
    {
        public UserForm3()
        {
            InitializeComponent();
        }

        private void SaveStudent()
        {
            string req = "";
            if (StudentData.BirthCert) req = req + "Birth Certificate, ";
            if (StudentData.Diploma) req = req + "Diploma, ";
            if (StudentData.GoodMoral) req = req + "Good Moral, ";
            if (StudentData.Grades) req = req + "Grades, ";
            if (StudentData.Form137) req = req + "Form 137, ";
            if (StudentData.Form138) req = req + "Form 138, ";
            req = req.TrimEnd(' ', ',');

            string constring = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constring);
            {
                con.Open();

                string query = "insert into studentdata (Name, Address, BirthDate, BirthPlace, Contact, Gender, Civil_Status, Citizenship, Elementary, Elem_Graduated, JuniorHigh, JHS_Graduated, SeniorHigh, SHS_Graduated, Course, Requirements, Status)" +
                    " values (@name, @address, @bd, @bp, @contact, @gender, @stat, @cship, @elem, @ey, @jh, @jy, @sh, @sy, @course, @req, 'Pending')";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", StudentData.FullName);
                cmd.Parameters.AddWithValue("@address", StudentData.Address);
                cmd.Parameters.AddWithValue("@bd", StudentData.BirthDate);
                cmd.Parameters.AddWithValue("@bp", StudentData.BirthPlace);
                cmd.Parameters.AddWithValue("@contact", StudentData.Contact);
                cmd.Parameters.AddWithValue("@gender", StudentData.Gender);
                cmd.Parameters.AddWithValue("@stat", StudentData.Status);
                cmd.Parameters.AddWithValue("@cship", StudentData.Citizenship);
                cmd.Parameters.AddWithValue("@elem", StudentData.Elementary);
                cmd.Parameters.AddWithValue("@ey", StudentData.ElementaryYear);
                cmd.Parameters.AddWithValue("@jh", StudentData.JuniorHigh);
                cmd.Parameters.AddWithValue("@jy", StudentData.JuniorYear);
                cmd.Parameters.AddWithValue("@sh", StudentData.SeniorHigh);
                cmd.Parameters.AddWithValue("@sy", StudentData.SeniorYear);
                cmd.Parameters.AddWithValue("@course", StudentData.Course);
                cmd.Parameters.AddWithValue("@req", req);
                cmd.ExecuteNonQuery();

                con.Close();
            }
        }

        private bool SlotStudent()
        {
            string constring = "server=localhost;database=enrolldb;user id=root;password=;";
            MySqlConnection con = new MySqlConnection(constring);
            {
                con.Open();

                string query = "update courseslot set Avail_Slot = Avail_Slot - 1 where Course = @slotcourse and Avail_Slot > 0";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@slotcourse", StudentData.Course);

                int slot = cmd.ExecuteNonQuery();

                if (slot == 0)
                {
                    con.Close();
                    return false;
                }
                return true;
            }
        }

        private void courseconfirm_Click(object sender, EventArgs e)
        {
            if (hm.Checked)
            {
                StudentData.Course = hm.Text;
            }
            else if (ahm.Checked)
            {
                StudentData.Course = ahm.Text;
            }
            else if (bsa.Checked)
            {
                StudentData.Course = bsa.Text;
            }
            else if (bsba.Checked)
            {
                StudentData.Course = bsba.Text;
            }
            else if (bsit.Checked)
            {
                StudentData.Course = bsit.Text;
            }
            else if (bscpe.Checked)
            {
                StudentData.Course = bscpe.Text;
            }
            else if (bsed.Checked)
            {
                StudentData.Course = bsed.Text;
            }
            else if (bseng.Checked)
            {
                StudentData.Course = bseng.Text;
            }
            else
            {
                MessageBox.Show("Please Select a Course", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure you want to enroll in " + StudentData.Course + "?", "Confirm Course", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.No)
            {
                return;
            }
                bool saved = SlotStudent();

            if (saved == false)
            {
                MessageBox.Show(StudentData.Course + " is full.", "Full", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveStudent();

                MessageBox.Show(StudentData.Course + " is Available.", "Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UserForm4 eform = new UserForm4();
                eform.Show();
                this.Hide();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to go BACK?", "Back", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UserForm2 reqform = new UserForm2();
                reqform.Show();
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

        private void bsed_CheckedChanged(object sender, EventArgs e)
        {
            if (bsed.Checked)
            {
                hm.Checked = false;
                ahm.Checked = false;
                bsa.Checked = false;
                bsba.Checked = false;
                bsit.Checked = false;
                bscpe.Checked = false;
                bseng.Checked = false;

                lblDescription.Text = "BSED(Elementary): Prepares future teachers to instruct core subjects in elementary school classrooms.";
            }
            else
            {
                lblDescription.Text = "";
            }
        }

        private void bseng_CheckedChanged(object sender, EventArgs e)
        {
            if (bseng.Checked)
            {
                hm.Checked = false;
                ahm.Checked = false;
                bsa.Checked = false;
                bsba.Checked = false;
                bsit.Checked = false;
                bscpe.Checked = false;
                bsed.Checked = false;

                lblDescription.Text = "BSED(Secondary):Prepares future teachers to instruct core subjects in high school classrooms.";
            }
            else
            {
                lblDescription.Text = "";
            }
        }

        private void hm_CheckedChanged(object sender, EventArgs e)
        {
            if (hm.Checked)
            {
                ahm.Checked = false;
                bsa.Checked = false;
                bsba.Checked = false;
                bsit.Checked = false;
                bscpe.Checked = false;
                bsed.Checked = false;
                bseng.Checked = false;

                lblDescription.Text = "BSHM: Trains students to manage hotel, restaurant, and resort operations.";
            }
            else
            {
                lblDescription.Text = "";
            }
        }

        private void ahm_CheckedChanged(object sender, EventArgs e)
        {
            if (ahm.Checked)
            {
                hm.Checked = false;
                bsa.Checked = false;
                bsba.Checked = false;
                bsit.Checked = false;
                bscpe.Checked = false;
                bsed.Checked = false;
                bseng.Checked = false;

                lblDescription.Text = "AHM: Provides foundational skills in food service, accommodation, and customer care for entry-level hospitality roles.";
            }
            else
            {
                lblDescription.Text = "";
            }
        }

        private void bsit_CheckedChanged(object sender, EventArgs e)
        {
            if (bsit.Checked)
            {
                hm.Checked = false;
                ahm.Checked = false;
                bsa.Checked = false;
                bsba.Checked = false;
                bscpe.Checked = false;
                bsed.Checked = false;
                bseng.Checked = false;

                lblDescription.Text = "BSIT: Focuses on software development, networking, and database management to solve business technology needs.";
            }
            else
            {
                lblDescription.Text = "";
            }
        }

        private void bscpe_CheckedChanged(object sender, EventArgs e)
        {
            if (bscpe.Checked)
            {
                hm.Checked = false;
                ahm.Checked = false;
                bsa.Checked = false;
                bsba.Checked = false;
                bsit.Checked = false;
                bsed.Checked = false;
                bseng.Checked = false;

                lblDescription.Text = "BSCPE: Combines electrical engineering and computer science to design and build computer hardware and software systems.";
            }
            else
            {
                lblDescription.Text = "";
            }
        }

        private void bsa_CheckedChanged(object sender, EventArgs e)
        {
            if (bsa.Checked)
            {
                hm.Checked = false;
                ahm.Checked = false;
                bsba.Checked = false;
                bsit.Checked = false;
                bscpe.Checked = false;
                bsed.Checked = false;
                bseng.Checked = false;

                lblDescription.Text = "BSA: Prepares students for careers in accounting, auditing, taxation, and the CPA licensure exam.";
            }
            else
            {
                lblDescription.Text = "";
            }
        }

        private void bsba_CheckedChanged(object sender, EventArgs e)
        {
            if (bsba.Checked)
            {
                hm.Checked = false;
                ahm.Checked = false;
                bsa.Checked = false;
                bsit.Checked = false;
                bscpe.Checked = false;
                bsed.Checked = false;
                bseng.Checked = false;

                lblDescription.Text = "BSBA: Covers core business management functions to prepare graduates for corporate roles or entrepreneurship.";
            }
            else
            {
                lblDescription.Text = "";
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}

