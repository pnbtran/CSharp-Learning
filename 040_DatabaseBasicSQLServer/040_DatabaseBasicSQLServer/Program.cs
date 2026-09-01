using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace _040_DatabaseBasicSQLServer
{
    internal class Program
    {
        static void CreateStudentTable(SqlConnection connection)
        {
            string createTableQuery = @" 
                        CREATE TABLE Student (
                            StID INT PRIMARY KEY IDENTITY (1,1), 
                            FullName NVARCHAR(100) NOT NULL, 
                            DoB DATE, 
                            Sex NVARCHAR(10), 
                            Address NVARCHAR(200), 
                            Email NVARCHAR(100), 
                            Phone NVARCHAR(15))";

            using (SqlCommand command = new SqlCommand (createTableQuery, connection))
            {
                command.ExecuteNonQuery(); 
                Console.WriteLine("Da tao bang 'Sinh vien' thanh cong.");
            }
        }
        static void CreateSubjectTable (SqlConnection connection)
        {
            string createTableQuery = @" 
                       CREATE TABLE Subject (
                            SubID INT PRIMARY KEY IDENTITY (1,1), 
                            Subject NVARCHAR(100) NOT NULL, 
                            CreditHour INT DEFAULT 3 NOT NULL,
                            Description NVARCHAR(500))";

            using (SqlCommand command = new SqlCommand (createTableQuery, connection))
            {
                command.ExecuteNonQuery(); 
                Console.WriteLine("Da tao bang 'Mon hoc' thanh cong.");
            }
        }

        public static void CreateTableIfNotExists (SqlConnection connection, string tableName, string createQuery )
        {
            string checkTableQuery = $@" 

                   IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES 
                                 WHERE TABLE_NAME = '{tableName}')
                            BEGIN 
                                {createQuery}
                                PRINT 'Bang {tableName} da duoc tao.'
                            END 
                            ELSE 
                            BEGIN 
                                PRINT 'Bang {tableName} da ton tai.' 
                            END 
                        ";  
            
            using (SqlCommand command = new SqlCommand (checkTableQuery, connection))
            {
                command.ExecuteNonQuery(); 
            }
        }

        static void Main(string[] args)
        {
            string connectionString = @"Server=localhost\SQLEXPRESS; 
                                        Database=master; 
                                        User Id=sa; 
                                        Password=MyPassword; 
                                        TrustServerCertificate=True";

            Console.WriteLine("Dang thiet lap ket noi den SQL Server...");

            // Ten database muon tao 
            string databaseName = "StudentManagement";

            // Lenh SQL de tao database 
            string createDbQuery = $"CREATE DATABASE {databaseName}";
            
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Mo ket noi den SQL Server
                    connection.Open();
                    Console.WriteLine("Ket noi thanh cong den SQL Server.");

                    // Tao doi tuong SqlCommand de thuc thi lenh SQL 
                    using (SqlCommand command = new SqlCommand(createDbQuery, connection))
                    {
                        command.ExecuteNonQuery();
                        Console.WriteLine($"Da tao Database '{databaseName}' thanh cong.");

                        // Tao bang Sinh vien 
                        CreateStudentTable(connection); 

                        CreateSubjectTable(connection);

                        Console.WriteLine("Da tao cac bang thanh cong."); 

                        // Kiem tra cac bang trong database 
                        string checkTableQuery = @" 
                                SELECT TABLE_NAME 
                                FROM INFORMATION_SCHEMA.TABLES 
                                WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_CATALOG = @DatabaseName";

                        using (SqlCommand checkCommand = new SqlCommand(checkTableQuery, connection))
                        {
                            checkCommand.Parameters.AddWithValue("@DatabaseName", databaseName); 

                            using (SqlDataReader reader = checkCommand.ExecuteReader())
                            {
                                Console.WriteLine("Cac bang trong database 'StudentManagement'.");
                                Console.WriteLine("--------------------------------------------");

                                while (reader.Read())
                                {
                                    Console.WriteLine($"- {reader["TABLE_NAME"]}");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi khi ket noi den SQL Server: {ex.Message}");
            }

            Console.ReadKey();

            // Kiem tra xem database da ton tai hay chua 
            string checkDbExistsQuery = $@" 
                              IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{databaseName}' )
                              BEGIN 
                                    CREATE DATABASE [{databaseName}]
                                    PRINT 'Database {databaseName} da duoc tao.'
                              END 
                              ELSE 
                              BEGIN 
                                    PRINT 'Database {databaseName} da ton tai.' 
                              END 
                              ";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(checkDbExistsQuery, connection))
                    {
                        command.ExecuteNonQuery();
                        Console.WriteLine($"Da kiem tra database '{databaseName}'.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi: {ex.Message}");
            }

            Console.ReadKey();

        }
    }
}
