using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace _041_Select_in_SQL
{
    internal class Program
    {

        static void ExecuteAndDisplayQuery(SqlConnection connection, string query)
        {
            using (SqlCommand command = new SqlCommand(query, connection))

            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.HasRows)
                {
      
                    Console.WriteLine(" " + new string ('-', 45));
                    
                    while (reader.Read())
                    {
                        string StudentID = reader["StudentID"].ToString();
                        string NameStudent = reader["NameStudent"].ToString();
                        string Sex = reader["Sex"].ToString();
                        string Grade = reader["Grade"].ToString();

                        Console.WriteLine($"    - {reader["StudentID"]} - " +
                                            $"{reader["NameStudent"]} - " +
                                            $"{reader["Sex"]} - " +
                                            $"{reader["Grade"]:0.00}");
                    }
                }
                else
                {
                    Console.WriteLine("Khong tim thay du lieu!");
                }
            }
        }

        static void Main(string[] args)
        {
            string connectionString = @"Server = localhost\SQLEXPRESS; 
                                        Database = StudentManagement; 
                                        User Id = sa; 
                                        Password = M_Pass; 
                                        TrustServerCertificate = True";

            try
            {
                Console.WriteLine("DANH SACH SINH VIEN");

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    Console.WriteLine("\n 1. Tat ca sinh vien: ");
                    string query1 = "SELECT StudentID, NameStudent, Sex,Grade FROM Student";
                    ExecuteAndDisplayQuery(connection, query1);

                    Console.WriteLine("\n 2. Sinh vien nu co diem trung binh tren 8.0: ");
                    string query2 = "SELECT StudentID, NameStudent, Sex, Grade FROM Student WHERE Sex = 'Female' AND Grade > 8.0";
                    ExecuteAndDisplayQuery(connection, query2);

                    Console.WriteLine("\n 3. Sinh vien co diem trung binh cao nhat: ");
                    string query3 = "SELECT TOP 1 StudentID, NameStudent, Sex, Grade FROM Student ORDER BY Grade DESC";
                    ExecuteAndDisplayQuery(connection, query3);
                }
            }
            catch (SqlException exSql)
            {
                Console.WriteLine($"Loi SQL: {exSql.Message}");
                Console.WriteLine($"Ma so loi SQL: {exSql.Number}"); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Loi: {ex.Message}"); 
            }

            Console.WriteLine("Nhan bat ki phim nao, de thoat chuong trinh: ");
            Console.ReadKey(); 

        }
    }
}