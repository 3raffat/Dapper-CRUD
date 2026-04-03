using Dapper;
using DapperDemo.Entity;
using Microsoft.Data.SqlClient;

namespace DapperDemo.Example.Students
{
    public class AddNewStudent
    {
        public static async Task ExcuteAsync(SqlConnection connection, Student student)
        {

            var sql = "INSERT INTO Students(FirstName, LastName, Email, BirthDate) VALUES (@FirstName, @LastName, @Email, @BirthDate)";

            var rowsAffected = await connection.ExecuteAsync(sql, student);

            if (rowsAffected > 0)
                Console.WriteLine("Student added successfully.");
            else
                Console.WriteLine("Failed to add student.");
        }
    }
}
