using AlexBlazorApp.Models;
using AlexBlazorApp.Services;
using Microsoft.AspNetCore.Components;

namespace AlexBlazorApp.Pages.EmpPages
{
    public partial class EmpEditComponent
    {
        [Parameter]
        public int id { get; set; }
        public Employee EmpObj { get; set; } = null;

        public List<Department> DeptList { get; set; }

        [Inject]//deont create but ask ioc containr (Service provider)
        public IService<Employee> EmpService { get; set; } //= new EmployeeService();
        [Inject]
        public IService<Department> DeptService { get; set; } //= new EmployeeService();

        [Inject]
        public NavigationManager NavManager { get; set; }
        protected override void OnInitialized()
        {
            Console.WriteLine($"id={id}");
            EmpObj = EmpService.GetById(id);
            DeptList = DeptService.GetAll();
            base.OnInitialized();
        }
        public void Save()
        {
            Console.WriteLine("Data Save Success");
            //call web api service put 
            NavManager.NavigateTo("/Emps");
        }
        public void NotSave()
        {
            Console.WriteLine("Invalid Submit");
        }
    }
}
