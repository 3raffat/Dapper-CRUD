using System;
using System.Collections.Generic;
using System.Text;

namespace DapperDemo.Entity
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;   
        public DateTime BirthDate { get; set; }
        public DateTime CreatedAt { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        public override string ToString()
        {
            return $"Id: {Id}, FullName: {FullName}, Email: {Email}, BirthDate: {BirthDate.ToShortDateString()}, CreatedAt: {CreatedAt}";
        }
    }

}
