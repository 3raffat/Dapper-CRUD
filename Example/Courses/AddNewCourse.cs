using Dapper;
using DapperDemo.Entity;
using Microsoft.Data.SqlClient;

namespace DapperDemo.Example.Courses
{
    public class AddNewCourse
    {
        public static async Task ExcuteAsync(SqlConnection connection, Course course)
        {

          var sql = "INSERT INTO Courses (Title, Description, Credits) VALUES  (@Title, @Description, @Credits)";

          var rowsAffected = await connection.ExecuteAsync(sql, course);

            if (rowsAffected > 0)
                Console.WriteLine("Course added successfully.");
            else
                Console.WriteLine("Failed to add Course.");

        }
    }
}
