using System;
using System.Collections.Generic;
using System.Data.SqlClient; // Use SqlClient for Microsoft SQL Server
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace FoodOrderingSystem
{
    public class FoodOrderingSystem
    {
        // Update your connection string for Microsoft SQL Server
        private const string connectionString = @"Data Source=VUPHAM\SQLEXPRESS;Initial Catalog=fosp;Integrated Security=True;";

        private static string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /*public static bool ValidateUser(string username, string password)
        {
            string hashedPassword = HashPassword(password);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND PasswordHash = @Password";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", hashedPassword);

                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while validating the user: " + ex.Message);
                return false;
            }
        }

        public static void AddMenuItem(string itemName, string description, decimal price)
        {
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
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the menu item: " + ex.Message);
            }
        }

        public static void EditMenuItem(int itemID, string itemName, string description, decimal price)
        {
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
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while editing the menu item: " + ex.Message);
            }
        }

        public static void DeleteMenuItem(int itemID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "DELETE FROM Menu WHERE ItemID = @ItemID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ItemID", itemID);

                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while deleting the menu item: " + ex.Message);
            }
        }

        public static List<Order> ViewOrders()
        {
            List<Order> orders = new List<Order>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM Orders";
                    SqlCommand command = new SqlCommand(query, connection);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Order order = new Order
                            {
                                OrderID = Convert.ToInt32(reader["OrderID"]),
                                CustomerID = Convert.ToInt32(reader["CustomerID"]),
                                ItemID = Convert.ToInt32(reader["ItemID"]),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                                OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                Status = reader["Status"].ToString()
                            };
                            orders.Add(order);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while viewing orders: " + ex.Message);
            }

            return orders;
        }

        // Implement other methods for browsing menu, placing orders, viewing order history, viewing assigned orders, and updating order status
    }*/

        public class Order
        {
            public int OrderID { get; set; }
            public int CustomerID { get; set; }
            public int ItemID { get; set; }
            public int Quantity { get; set; }
            public decimal TotalPrice { get; set; }
            public DateTime OrderDate { get; set; }
            public string Status { get; set; }
        }

        class Program
        {
            static void Main(string[] args)
            {

                Application.Run(new LoginForm());


            }
        }
    }
}