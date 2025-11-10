using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment2.Models
{

    public class StuCrsRes
    {

        [ForeignKey("Student")]
        public int StudentId { get; set; }

      
        [ForeignKey("Course")]
        public int CourseId { get; set; }

     
        public int State { get; set; }

     
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}