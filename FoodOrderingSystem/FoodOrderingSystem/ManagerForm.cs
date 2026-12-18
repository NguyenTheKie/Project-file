using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace FoodOrderingSystem
{
    public partial class ManagerForm : Form
    {
        private const string connectionString = @"Data Source=VUPHAM\SQLEXPRESS;Initial Catalog=fosp;Integrated Security=True;";

        public ManagerForm()
        {
            InitializeComponent();
            RefreshMenuItems();
            btnAdd.Click += (ev,arg) => 
            {
                btnAdd_Click(ev,arg);
            };
            btnEdit.Click += (ev, arg) =>
            {
                btnEdit_Click(ev, arg);
            };
            btnDelete.Click += (ev, arg) =>
            {
                btnDelete_Click(ev, arg);
            };
        }

        private void ManagerForm_Load(object sender, EventArgs e)
        {
            RefreshMenuItems();
        }

        private void RefreshMenuItems()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT ItemID, ItemName, Description, Price FROM Menu";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable menuTable = new DataTable();
                    adapter.Fill(menuTable);

                    dgvMenu.DataSource = menuTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading menu items: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string itemName = txtItemName.Text;
            string description = txtDescription.Text;
            double.TryParse(numericPrice.Text, out double price);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "INSERT INTO Menu (ItemName, Description, Price) VALUES (@ItemName, @Description, @Price)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ItemName", itemName);
                    command.Parameters.AddWithValue("@Description", description);
                    command.Parameters.AddWithValue("@Price", price);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Menu item added successfully.");
                    RefreshMenuItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding the menu item: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int itemID = Convert.ToInt32(dgvMenu.CurrentRow.Cells["ItemID"].Value);
            string itemName = txtItemName.Text;
            string description = txtDescription.Text;
            double.TryParse(numericPrice.Text, out double price);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "UPDATE Menu SET ItemName = @ItemName, Description = @Description, Price = @Price WHERE ItemID = @ItemID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ItemName", itemName);
                    command.Parameters.AddWithValue("@Description", description);
                    command.Parameters.AddWithValue("@Price", price);
                    command.Parameters.AddWithValue("@ItemID", itemID);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Menu item updated successfully.");
                    RefreshMenuItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while editing the menu item: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int itemID = Convert.ToInt32(dgvMenu.CurrentRow.Cells["ItemID"].Value);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "DELETE FROM Menu WHERE ItemID = @ItemID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ItemID", itemID);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Menu item deleted successfully.");
                    RefreshMenuItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while deleting the menu item: " + ex.Message);
            }
        }

        
    }
}
