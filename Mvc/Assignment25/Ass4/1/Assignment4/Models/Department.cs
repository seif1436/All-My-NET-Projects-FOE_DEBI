using System.Collections.Generic;

namespace Assignment2.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? MgrName { get; set; }


        public virtual List<Student> Students { get; set; } = new List<Student>();
        public virtual List<Teacher> Teachers { get; set; } = new List<Teacher>();
        public virtual List<Course> Courses { get; set; } = new List<Course>();
    }
}