using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq.Expressions;
using System.Text;
using System.Windows.Forms;

namespace studentenrollment
{
    public partial class UserForm2 : Form
    {
        public UserForm2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "All Files(*.*)|*.*";

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(dialog.FileName);
                StudentData.BirthCert = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "All Files(*.*)|*.*";

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                pictureBox2.Image = Image.FromFile(dialog.FileName);
                StudentData.Diploma = true;
            }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "All Files(*.*)|*.*";

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                pictureBox3.Image = Image.FromFile(dialog.FileName);
                StudentData.GoodMoral = true;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "All Files(*.*)|*.*";

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                pictureBox4.Image = Image.FromFile(dialog.FileName);
                StudentData.Grades = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "All Files(*.*)|*.*";

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                pictureBox5.Image = Image.FromFile(dialog.FileName);
                StudentData.Form137 = true;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "All Files(*.*)|*.*";

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                pictureBox6.Image = Image.FromFile(dialog.FileName);
                StudentData.Form138 = true;
            }
        }

        private void btnsubmit2_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null && pictureBox2.Image == null && pictureBox3.Image == null &&
                pictureBox4.Image == null && pictureBox5.Image == null && pictureBox1.Image == null)
            {
                MessageBox.Show("Your Requirements are empty \nPlease Submit Requirements", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Submitted Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UserForm3 course = new UserForm3();
                course.Show();
                this.Hide();
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to go BACK?", "Back", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UserForm1 studform = new UserForm1();
                studform.Show();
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

        private void UserForm2_Load(object sender, EventArgs e)
        {

        }
    }

}
