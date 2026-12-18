using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace FoodOrderingSystem
{
    public partial class ShipperForm : Form
    {
        private const string connectionString = @"Data Source=VUPHAM\SQLEXPRESS;Initial Catalog=fosp;Integrated Security=True;";

        public ShipperForm()
        {
            InitializeComponent();
            RefreshOrders();
        }

        private void ShipperForm_Load(object sender, EventArgs e)
        {
            RefreshOrders();
        }

        private void RefreshOrders()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Orders3";
                    //string query = "select Orders2.ItemID, Orders2.OrderID, Menu.ItemName, Menu.Price from Orders2, Menu\r\nwhere Orders2.ItemID = Menu.ItemID and Orders2.ItemID = 2";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable menuTable = new DataTable();
                    adapter.Fill(menuTable);

                    dgvOrders3.DataSource = menuTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading orders: " + ex.Message);
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            // Example: Implement order status update logic
            MessageBox.Show("Order status updated successfully.");
            RefreshOrders();
        }
    }
}
