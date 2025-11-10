using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment2.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int MinDegree { get; set; }

 
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        // Navigation Properties

        public virtual Department? Department { get; set; }

       
        public virtual List<Teacher> Teachers { get; set; } = new List<Teacher>();

        public virtual List<StuCrsRes> StuCrsRes { get; set; } = new List<StuCrsRes>();
    }
}