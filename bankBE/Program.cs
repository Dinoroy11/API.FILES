using Microsoft.Data.SqlClient;

using System.Data.SqlTypes;

namespace bankBE
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(Options =>
            {
                Options.AddPolicy("AllowFrontend",
                    Policy =>
                    {
                        Policy.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });
            });

            var app = builder.Build();

            app.UseCors("AllowFrontend");

            app.MapGet("/dino", () => GetAllAccounts());

            app.Run();
        }
        public static List<object> GetAllAccounts()
        {
             string connectionstring = "Server = (localdb)\\MSSQLLocalDB;Database=bankDB;Trusted_connection=True;TrustServerCertificate=True;";

            SqlConnection connection = new SqlConnection(connectionstring);

            connection.Open();

            string query = "select  * from accounts";

            SqlCommand command = new SqlCommand(query, connection);

            SqlDataReader reader = command.ExecuteReader();

            List<object> accounts = new List<object>();

            while (reader.Read())
            {
                var account = new
                {
                    ID = reader["ID"],
                    accountholder = reader["AccountHolder"],
                    balance = Convert.ToDecimal(reader["balance"])
                };

                accounts.Add(account);
            }

            connection.Close();
        
            return accounts;
        }
    }
}
 