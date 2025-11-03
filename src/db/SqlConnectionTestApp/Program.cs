using System;
using System.Data.SqlClient;

namespace SqlConnectionTestApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Replace with your actual connection string
            string connectionString = "Server=3.80.166.47;Initial Catalog=TradeManagement;User ID=sa;Password=yourStrong(!)Password;Pooling=false;TrustServerCertificate=true";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    Console.WriteLine("Connection successful!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Connection failed:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}