using AlexBlazorApp.Models;

namespace AlexBlazorApp.Services
{
    public class EmployeeService : IService<Employee>
    {
        //restful api
        List<Employee> employees;
        public EmployeeService()
        {
            employees=new List<Employee>() { 
                new Employee(){ Id=1,Name="Ahmed",Salary=10000,DepartmentId=1},
                new Employee(){ Id=2,Name="Sara",Salary=10000,DepartmentId=2},
                new Employee(){ Id=3,Name="Mohamed",Salary=10000,DepartmentId=3},
                new Employee(){ Id=4,Name="alaa",Salary=10000,DepartmentId=4},
            };
        }
        public List<Employee> GetAll()
        {
            return employees;
        }

        public Employee GetById(int id)
        {
            return employees.FirstOrDefault(e => e.Id == id);
        }
    }
}
