using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ToDoNew.Models
{
    public class ToDo: BaseEntity
    {
        
        
        [Required(ErrorMessage ="Title is Required")]
        public string Title { get; set; } = string.Empty;

        [DataType(DataType.MultilineText)]
        public string Details { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Display(Name ="Is Done")]

        public bool IsDone { get; set; }






    }
}
