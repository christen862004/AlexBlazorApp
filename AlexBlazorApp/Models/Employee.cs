using System.ComponentModel.DataAnnotations;

namespace AlexBlazorApp.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Name Required")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Name must be from 2 to 50 chars")]
        public string Name { get; set; }
        
        [Range(7000,50000)]
        public int Salary { get; set; }
        public int DepartmentId { get; set; }

        public override string ToString()
        {
            return $"Id={Id}\t Name={Name}\t Salary={Salary}\t DeptId={DepartmentId}";
        }
    }
}
