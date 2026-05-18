namespace AlexBlazorApp.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
        public int DepartmentId { get; set; }

        public override string ToString()
        {
            return $"Id={Id}\t Name={Name}\t Salary={Salary}\t DeptId={DepartmentId}";
        }
    }
}
