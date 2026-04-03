using DapperDemo.Example.Enroll;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DapperDemo
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
               .AddJsonFile("appsettings.json")
               .Build();

            var sqlconnection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));

            await GetAllStudentsWithTheirCourses.ExcuteAsync(sqlconnection);

        }
    }
}
