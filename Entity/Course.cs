using System;
using System.Collections.Generic;
using System.Text;

namespace DapperDemo.Entity
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Credits { get; set; }

        public override string ToString()
        {
            return $"Id: {Id} Title: {Title} Description: {Description} Credits:{Credits} ";
        }
    }
}
