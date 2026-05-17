using AlexBlazorApp.Models;

namespace AlexBlazorApp.Pages
{
    public partial class DepartmentComponent
    {
        public int DeptID { get; set; }
        public Department DeptObj { get; set; }
        public List<Department> DeptList { get; set; }

        public DepartmentComponent()
        {
            DeptList = new List<Department>() { 
                new Department(){ Id=1,Name="SD"},
                new Department(){ Id=2,Name="OS"},
                new Department(){ Id=3,Name="UI"},
                new Department(){ Id=4,Name="DM"},
            };
            //DeptObj = new Department() { Id = 1, Name = "SD" };
        }
        public void LoadDept()
        {
            DeptObj= DeptList.FirstOrDefault(d => d.Id == DeptID);
        }
    }
}
