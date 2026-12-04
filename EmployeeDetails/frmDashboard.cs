using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class frmDashboard : Form
    {
        private string connStr = ConfigurationManager
            .ConnectionStrings["connString"].ConnectionString;

        public frmDashboard()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            LoadEmployees("");
        }

        private void LoadEmployees(string keyword)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT EmpId, EmpName, EmpAge, EmpContact, EmpGender FROM Emp_details " +
                    "WHERE EmpId LIKE @kw OR EmpName LIKE @kw", con))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                    dgvSearchResult.DataSource = dt;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadEmployees(txtSearch.Text.Trim());
        }

        private void btnManageEmployee_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.FormClosed += (s, args) => LoadEmployees(txtSearch.Text.Trim());
            f.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new frmLogin().Show();
                this.Hide();
            }
        }
    }
}