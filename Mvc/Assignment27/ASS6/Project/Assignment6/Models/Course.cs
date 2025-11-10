using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment2.Models
{
    public class Course
    {
        public int Id { get; set; }

        // REQUIRED + StringLength
        [Required(ErrorMessage = "Course Name is required.")]
        [StringLength(100)]
        public string Name { get; set; } 

        // REQUIRED + RANGE
        [Required(ErrorMessage = "Minimum Degree is required.")]
        [Range(0, 100, ErrorMessage = "Minimum Degree must be between 0 and 100.")]
        public int MinDegree { get; set; }

        // Foreign Key
        [ForeignKey("Department")]
        [Display(Name = "Department")] 
        public int DepartmentId { get; set; }

        // Navigation Properties
        public virtual Department? Department { get; set; } 

        public virtual List<Teacher> Teachers { get; set; } = new List<Teacher>();
        public virtual List<StuCrsRes> StuCrsRes { get; set; } = new List<StuCrsRes>();
    }
}