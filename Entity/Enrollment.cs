using System;
using System.Collections.Generic;
using System.Text;

namespace DapperDemo.Entity
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public decimal? Grade { get; set; }
        public DateTime EnrolledAt { get; set; }
    }

}
