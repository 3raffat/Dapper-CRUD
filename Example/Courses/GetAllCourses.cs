using Dapper;
using DapperDemo.Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace DapperDemo.Example.Courses
{
    public class GetAllCourses
    {
        public static async Task ExcuteAsync(SqlConnection connection)
        {

            var sql = "SELECT * FROM Courses";

            var courses = await connection.QueryAsync<Course>(sql);

            foreach (var item in courses)
            {
                Console.WriteLine(item);
                Console.WriteLine("----");
            }

        }

    }
}
