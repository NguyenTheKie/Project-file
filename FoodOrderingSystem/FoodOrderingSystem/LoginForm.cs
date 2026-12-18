using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace FoodOrderingSystem
{
    public partial class LoginForm : Form
    {
        private const string connectionString = @"Data Source=VUPHAM\SQLEXPRESS;Initial Catalog=fosp;Integrated Security=True;";

        public LoginForm()
        {
            InitializeComponent();
        }


        private string ValidateUser(string username, string password)
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Users WHERE Username = @Username AND PasswordHash = @Password";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Select().Length > 0)
                    return dt.Select()[0]["UserType"].ToString().Trim();
                return "";

            }
        }


        private void ShowUserForm(string username)
        {
            // Determine user role and show respective form
            // Example: For simplicity, assuming roles based on username format (e.g., manager1, customer1, shipper1)

            if (username.ToLower().StartsWith("manager"))
            {
                ManagerForm managerForm = new ManagerForm();
                managerForm.Show();
            }
            else if (username.ToLower().StartsWith("customer"))
            {
                CustomerForm customerForm = new CustomerForm(username);
                customerForm.Show();
            }
            else if (username.ToLower().StartsWith("shipper"))
            {
                ShipperForm shipperForm = new ShipperForm();
                shipperForm.Show();
            }

            this.Hide(); // Hide the login form
        }

        private void Login_Click(object sender, EventArgs e)
        {

            if (ValidateUser(txtUsername.Text, txtPassword.Text) == "manager")
            {
                Form form1 = new ManagerForm();
                form1.Show();
                this.Hide();
            }
            if (ValidateUser(txtUsername.Text,txtPassword.Text) == "customer")
            {
                Form form2 = new CustomerForm(txtUsername.Text);
                form2.Show();
                this.Hide();
            }
            if (ValidateUser(txtUsername.Text, txtPassword.Text) == "shipper")
            {
                Form form3 = new ShipperForm();
                form3.Show();
                this.Hide();
            }

        }
    }
}