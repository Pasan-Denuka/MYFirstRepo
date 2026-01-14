using System.ComponentModel.DataAnnotations;

namespace ToDoNew.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }  // Primary key

        public string CreatedBy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }
    }
}
