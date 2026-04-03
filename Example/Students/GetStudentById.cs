using Dapper;
using DapperDemo.Entity;
using Microsoft.Data.SqlClient;

namespace DapperDemo.Example.Students
{
    public class GetStudentById
    {
        public static async Task ExcuteAsync(SqlConnection connection, int stdId)
        {

            var sql = "SELECT * FROM Students WHERE Id = @Id";

            var student = await connection.QuerySingleOrDefaultAsync<Student>(sql, new { Id = stdId });

            Console.WriteLine(student);

        }
    }
}
