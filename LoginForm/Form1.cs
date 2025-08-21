using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LoginForm
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=DESKTOP-PBSVFLF\SQLEXPRESS;Initial Catalog=LoginDB;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
        if(string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
        lblStatus.Text = "Please enter both Username and Password.";
        return;
        }
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
        string query = "SELECT * FROM Users WHERE Username=@username AND Password=@password";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                 MessageBox.Show("✅ Login Successful!");
                    lblStatus.Text = "Welcome " + txtUsername.Text + "!";
                }
            else
                {
                MessageBox.Show("❌ Invalid Credentials.");
                    lblStatus.Text = "Login Failed!";
                }
            conn.Close();
            }
        }
    }
}
