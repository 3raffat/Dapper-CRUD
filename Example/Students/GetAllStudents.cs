using Dapper;
using DapperDemo.Entity;
using Microsoft.Data.SqlClient;

namespace DapperDemo.Example.Students
{
    public class GetAllStudents
    {
        public static async Task ExcuteAsync(SqlConnection connection)
        {

            var sql = "SELECT * FROM Students";

            var students = await connection.QueryAsync<Student>(sql);

            foreach (var student in students)
            {
                Console.WriteLine(student);
                Console.WriteLine("----");
            }
        }
    }
}
