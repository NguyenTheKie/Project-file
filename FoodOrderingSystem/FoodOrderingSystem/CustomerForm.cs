using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace FoodOrderingSystem
{
    public partial class CustomerForm : Form
    {
        private const string connectionString = @"Data Source=VUPHAM\SQLEXPRESS;Initial Catalog=fosp;Integrated Security=True;";
        private string Username;
        private decimal totalPrice = 0;
        public CustomerForm(string ID)
        {
            Username = ID;
            InitializeComponent();
            RefreshMenuItems();
         

            btnAdd.Click += (ev, arg) =>
            {
                DataGridViewRow dr = dgvMenu.SelectedRows[0];
                string value = dr.Cells[0].Value.ToString();
                int iID = int.Parse(value);
                CreateOrder(iID);
            };
        }
        public void CreateOrder(int itemID) 
        {
            
            string quantity = txtQuantity.Text;
            

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    Random ran = new Random();
                    int iID = ran.Next(999999);
                    /*string priceQuery = "SELECT Price FROM Menu WHERE ItemID = @ItemID";
                    SqlCommand priceCommand = new SqlCommand(priceQuery, connection);
                    priceCommand.Parameters.AddWithValue("@ItemID", itemID);
                    decimal itemPrice = (decimal)priceCommand.ExecuteScalar();

                    decimal orderTotal = itemPrice * Qua;
                    totalPrice += orderTotal;*/

                    string query = "INSERT INTO Orders3 VALUES (@OrderID, @CustomerID, @ItemID, @Quantity, 0)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderID", iID);
                    command.Parameters.AddWithValue("@CustomerID", Username);
                    command.Parameters.AddWithValue("@ItemID", itemID);
                    command.Parameters.AddWithValue("@Quantity", txtQuantity.Text);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Menu item added successfully.");
                    lblTotalPrice.Text = "Total Price: " + totalPrice.ToString("N0") + " VND";
                    RefreshMenuItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding the menu item: " + ex.Message);
            }
        }

        private void CustomerForm_Load(object sender, EventArgs e)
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
                    //string query = "select Orders2.ItemID, Orders2.OrderID, Menu.ItemName, Menu.Price from Orders2, Menu\r\nwhere Orders2.ItemID = Menu.ItemID and Orders2.ItemID = 2";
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

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            // Example: Implement order placement logic
            MessageBox.Show("Order placed successfully.");
            RefreshMenuItems();
        }

        private void btnPO_Click(object sender, EventArgs e)
        {

        }
        

        private void Quantity_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnRemove_Click (object sender, EventArgs e) 
        {
            int ItemID = Convert.ToInt32(dgvMenu.CurrentRow.Cells["ItemID"].Value);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Prepare the SQL query to delete the order item
                    string query = "DELETE FROM OrderItems WHERE ItemID = @ItemID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ItemID", ItemID);

                    // Execute the query
                    command.ExecuteNonQuery();

                    MessageBox.Show("Order item deleted successfully.");
                    RefreshMenuItems(); // Call a method to refresh the order items in your DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while deleting the order item: " + ex.Message);
            }
        }
    }
}
