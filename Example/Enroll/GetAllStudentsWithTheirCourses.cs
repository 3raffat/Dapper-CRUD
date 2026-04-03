using Dapper;
using DapperDemo.Entity;
using Microsoft.Data.SqlClient;

namespace DapperDemo.Example.Enroll
{
    public class GetAllStudentsWithTheirCourses
    {
        public static async Task ExcuteAsync(SqlConnection connection)
        {

            var sql = @"
                SELECT s.FirstName + ' ' + s.LastName AS StudentName, c.Title AS CourseTitle, e.Grade
                FROM Enrollments e
                INNER JOIN Students s ON e.StudentId = s.Id
                INNER JOIN Courses c ON e.CourseId = c.Id";

            var studentCourses = await connection.QueryAsync<StudentCourse>(sql);
            foreach (var sc in studentCourses)
            {
                Console.WriteLine($"Student: {sc.StudentName}, Course: {sc.CourseTitle}, Grade: {sc.Grade}");
                Console.WriteLine("----");
            }
        }
    }
}
