using AlexBlazorApp.Models;

namespace AlexBlazorApp.Services
{
    public class DepartmentService : IService<Department>
    {
        List<Department> departmentList;
        public DepartmentService()
        {
            departmentList = new List<Department>() { 
                new Department(){ Id=1,Name="sd"},
                new Department(){ Id=2,Name="Os"},
                new Department(){ Id=3,Name="UI"},
                new Department(){ Id=4,Name="xyz"},
            };
        }
        public List<Department> GetAll()
        {
            return departmentList;
        }

        public Department GetById(int id)
        {
            return departmentList.FirstOrDefault(d => d.Id == id);
        }
    }
}
