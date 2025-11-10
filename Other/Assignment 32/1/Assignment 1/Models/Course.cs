using System.ComponentModel.DataAnnotations; 

namespace Assignment_1.Models
{
    public class Course
    {
        [Key] 
        public int Id { get; set; }

        [StringLength(50)] 
        public string crs_name { get; set; }

        [StringLength(150)] 
        public string crs_desc { get; set; }

        public int Duration { get; set; }
    }
}