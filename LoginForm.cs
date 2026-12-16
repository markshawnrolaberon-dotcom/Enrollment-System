using MySql.Data.MySqlClient;
using System.Diagnostics.Eventing.Reader;

namespace studentenrollment
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {

            string constring = "server=localhost;database=enrolldb;user id=root;password=;";

            MySqlConnection con = new MySqlConnection(constring);
            {
                con.Open();

                string query = "select roles from login where username=@u and password=@p";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", txt1.Text);
                cmd.Parameters.AddWithValue("@p", txt2.Text);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string roles = result.ToString();
                    MessageBox.Show("Login Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (roles == "student")
                    {
                        UserForm1 form = new UserForm1();
                        form.Show();
                        this.Hide();
                    }
                    else if (roles == "admin")
                    {
                        AdminForm1 admin = new AdminForm1();
                        admin.Show();
                        this.Hide();
                    }
                    else if (roles == "superadmin")
                    {
                        SuperAdmin1 sAdmin = new SuperAdmin1();
                        sAdmin.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Incorrect username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                con.Close();

            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

            if (checkBox1.Checked)
            {
                txt2.UseSystemPasswordChar = false;

            }
            else
            {
                txt2.UseSystemPasswordChar = true;
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
