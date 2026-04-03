using Dapper;
using Microsoft.Data.SqlClient;

namespace DapperDemo.Example.Students
{
    public class UpdateStudent
    {
        public static async Task ExcuteAsync(SqlConnection connection, int stdId, string FirstName)
        {

            var sql = "UPDATE Students SET FirstName = @FirstName WHERE Id = @Id";

          var rowsAffected = await connection.ExecuteAsync(sql, new { Id = stdId , FirstName = FirstName });

            if (rowsAffected > 0)
                Console.WriteLine("Student updated successfully.");
            else
                Console.WriteLine("Failed to update student.");
        }
    }
}
