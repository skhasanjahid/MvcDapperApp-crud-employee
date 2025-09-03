using System.ComponentModel.DataAnnotations;

namespace MvcDapperApp.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Department")]
        public string DepartmentName { get; set; } = "";
    }
}
