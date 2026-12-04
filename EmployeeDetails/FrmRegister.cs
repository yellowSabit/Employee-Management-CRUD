using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class frmRegister : Form
    {
        private string connStr = ConfigurationManager
            .ConnectionStrings["connString"].ConnectionString;

        public frmRegister()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "" || txtConPassword.Text == "")
            {
                MessageBox.Show("All fields are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPassword.Text != txtConPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtConPassword.Clear();
                txtPassword.Focus();
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    using (SqlCommand chk = new SqlCommand(
                        "SELECT COUNT(*) FROM tbl_users WHERE Username=@u", con))
                    {
                        chk.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        if ((int)chk.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Username already exists. Choose another.",
                                "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    using (SqlCommand ins = new SqlCommand(
                        "INSERT INTO tbl_users (Username, Password) VALUES (@u, @p)", con))
                    {
                        ins.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        ins.Parameters.AddWithValue("@p", txtPassword.Text.Trim());
                        ins.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Account created successfully! Please log in.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                new frmLogin().Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            new frmLogin().Show();
            this.Hide();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConPassword.Clear();
            txtUsername.Focus();
        }
    }
}