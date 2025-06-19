using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dottedtable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=localhost;Database=college;Uid=root;Pwd=yourpassword;";

            using (MySqlconnection conn = new MySqlconnection(connectionString))
            {
                try
                {
                    conn.Open();
                    Console.WriteLine("Connected to MySQL database.\n");

                    string query = "SELECT * FROM students"; // Change table name as needed
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    // Print Header
                    Console.WriteLine("+------------+------------+----------------------+");
                    Console.WriteLine("| ID         | Name       | Email                |");
                    Console.WriteLine("+------------+------------+----------------------+");

                    // Print Rows
                    while (reader.Read())
                    {
                        Console.WriteLine($"| {reader["id"],-10} | {reader["name"],-10} | {reader["email"],-20} |");
                    }

                    // Print Footer
                    Console.WriteLine("+------------+------------+----------------------+");

                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
