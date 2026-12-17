using InventoryDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryDB
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void SaveLoginToDatabase(Login user)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"INSERT INTO Users
                       (Username, PasswordHash)
                       VALUES
                       (@User, @Pass)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@User", user.Username);
                    cmd.Parameters.AddWithValue("@Pass", user.Password);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private bool UsernameExists(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT COUNT(*) FROM Users
                       WHERE Username = @User";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@User", username);

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }
        private bool AuthenticateUser(Login user)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"SELECT COUNT(*) FROM Users
                       WHERE Username = @User
                       AND PasswordHash = @Pass";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@User", user.Username);
                    cmd.Parameters.AddWithValue("@Pass", user.Password);

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }

        public class LoginValidator
        {
            public bool ValidateNewUser(string username, string password, string confirmPassword, out string message)
            {
                if (string.IsNullOrWhiteSpace(username))
                {
                    message = "Username is required.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    message = "Password is required.";
                    return false;
                }

                if (password != confirmPassword)
                {
                    message = "Passwords do not match.";
                    return false;
                }

                message = "";
                return true;
            }
        }

        public static class PasswordManager
        {
            public static string HashPassword(string password)
            {
                using (SHA256 sha = SHA256.Create())
                {
                    byte[] bytes =
                        sha.ComputeHash(
                            Encoding.UTF8.GetBytes(password));

                    StringBuilder builder =
                        new StringBuilder();

                    foreach (byte b in bytes)
                    {
                        builder.Append(b.ToString("x2"));
                    }

                    return builder.ToString();
                }
            }
        }
        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = userBox.Text.Trim();
            string password = passBox.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a username and password.");
                return;
            }

            string hashedPassword = PasswordManager.HashPassword(password);

            Login user = new Login(username, hashedPassword);

            try
            {
                if (AuthenticateUser(user))
                {
                    MessageBox.Show("Login successful!");

                    this.Hide();

                    using (DashboardForm dashboard = new DashboardForm())
                    {
                        dashboard.ShowDialog();
                    }

                    passBox.Clear();
                    confirmBox.Clear();

                    this.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            using (DashboardForm dashboard =
                new DashboardForm(user.Username))
            {
                dashboard.ShowDialog();
            }
        }
        private void registerBtn_Click(object sender, EventArgs e)
        {

            string username = userBox.Text.Trim();
            string password = passBox.Text;
            string confirmPassword = confirmBox.Text;

            LoginValidator validator = new LoginValidator();

            if (!validator.ValidateNewUser(username,
                                           password,
                                           confirmPassword,
                                           out string message))
            {
                MessageBox.Show(message);
                return;
            }

            try
            {
                if (UsernameExists(username))
                {
                    MessageBox.Show("Username already exists.");
                    return;
                }

                string hashedPassword =
                    PasswordManager.HashPassword(password);

                Login user = new Login(username, hashedPassword);

                SaveLoginToDatabase(user);

                MessageBox.Show("User successfully registered!");

                userBox.Clear();
                passBox.Clear();
                confirmBox.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        class Login
        {
            public string Username { get; set; }
            public string Password { get; set; }

            public Login(string username, string password)
            {
                Username = username;
                Password = password;
            }
        }

    }
}
