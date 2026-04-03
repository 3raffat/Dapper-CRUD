using System;
using System.Collections.Generic;
using System.Text;

namespace DapperDemo.Entity
{
    public class StudentCourse
    {
        public string StudentName { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public decimal? Grade { get; set; }
    }
}
