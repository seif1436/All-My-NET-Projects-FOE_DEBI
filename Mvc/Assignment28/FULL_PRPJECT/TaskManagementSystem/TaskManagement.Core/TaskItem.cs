using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Core
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; }

      
        public DateTime? DueDate { get; set; }
      
    }
}