using System.Data;
using Microsoft.Data.SqlClient;

namespace Task09.SqlConnections
{
    public class DbContext
    {
        public const string ConnectionString =
            "Server=.;Database=ShopDb;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";
        public List<Customer> GetCustomers()
        {
            var output = new List<Customer>();

            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand("dbo.spGetCustomers", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                output.Add(new Customer
                {
                    Id = Convert.ToInt16(reader["Id"]),
                    Name = reader["Name"].ToString() ?? "",
                    personalId = reader["PersonalID"].ToString() ?? "",
                    Phone = reader["Phone"].ToString() ?? "",
                    mail = reader["Mail"].ToString() ?? "",
                    Address = reader["Address"].ToString() ?? ""
                });
            }

            return output;
        }

        public void InsertCustomer(Customer customer)
        {
            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand("dbo.spInsertCustomer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@personalId", customer.personalId);
            cmd.Parameters.AddWithValue("@phone", customer.Phone);
            cmd.Parameters.AddWithValue("@mail", customer.mail);
            cmd.Parameters.AddWithValue("@address", customer.Address);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public int UpdateCustomer(Customer customer)
        {
            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand("dbo.spUpdateCustomer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", customer.Id);
            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@personalId", customer.personalId);
            cmd.Parameters.AddWithValue("@phone", customer.Phone);
            cmd.Parameters.AddWithValue("@mail", customer.mail);
            cmd.Parameters.AddWithValue("@address", customer.Address);

            conn.Open();
            return cmd.ExecuteNonQuery();     
        }

        public int DeleteCustomer(short id)
        {
            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand("dbo.spDeleteCustomer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            return cmd.ExecuteNonQuery();     
        }
    }
}
