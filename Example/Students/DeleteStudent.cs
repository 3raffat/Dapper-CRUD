using Dapper;
using Microsoft.Data.SqlClient;

namespace DapperDemo.Example.Students
{
    public class DeleteStudent
    {
        public static async Task ExcuteAsync(SqlConnection connection, int stdId)
        {
            var sql = "DELETE FROM Students WHERE Id = @Id";

            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = stdId });

            if (rowsAffected > 0)
                Console.WriteLine("Student deleted successfully.");
            else
                Console.WriteLine("Failed to delete student.");
        }
    }
}
