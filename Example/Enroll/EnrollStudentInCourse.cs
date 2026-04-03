using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace DapperDemo.Example.Enroll
{
    public class EnrollStudentInCourse
    {
        public static async Task ExcuteAsync(SqlConnection connection, int studentId, int courseId)
        {
            var sql = "INSERT INTO Enrollments (StudentId, CourseId) VALUES (@StudentId, @CourseId)";
            var parameters = new
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledAt = DateTime.UtcNow
            };
            var rowsAffected = await connection.ExecuteAsync(sql, parameters);

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Student with ID {studentId} has been enrolled in course with ID {courseId}.");
            }
            else
            {
                Console.WriteLine("Failed to enroll student in course.");
            }
        }
    }
}
