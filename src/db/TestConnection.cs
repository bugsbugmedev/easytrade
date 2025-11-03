using (SqlConnection conn = new SqlConnection("Server=3.80.166.47;Initial Catalog=TradeManagement;User ID=sa;Password=yourStrong(!)Password;Pooling=false;TrustServerCertificate=true"))
 {
     conn.Open();
     Console.WriteLine("Connection successful!");
 }