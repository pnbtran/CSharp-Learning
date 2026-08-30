using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _039_IntroSQLServerExpress
{
    internal class Program
    {

        static void Main(string[] args)
        {
            string connectionString = @"Server=localhost\SQLEXPRESS; Database=master; User Id=sa; Password=Mypassword; TrustServerCertificate=True";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    Console.WriteLine("- Kết nối SQL Server thành công!");
                    Console.WriteLine($"\n- Phiên bản: {connection.ServerVersion}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi kết nối: {ex.Message}");
            }

            using (SqlConnection connection1 = new SqlConnection(connectionString))
            {
                connection1.Open();

                // Tạo database 
                string createDbQuery = @"
                    IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'StudentManagement')
                    BEGIN 
                        CREATE DATABASE StudentManagement;
                        PRINT 'Database StudentManagement đã được tạo thành công.';
                    END

                    ELSE
                    BEGIN
                        PRINT 'Database StudentManagement đã tồn tại.';
                    END";

                using (SqlCommand command = new SqlCommand(createDbQuery, connection1))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("\n- Đã thực hiện tạo Database.");
                }
            }
        }
    }
}