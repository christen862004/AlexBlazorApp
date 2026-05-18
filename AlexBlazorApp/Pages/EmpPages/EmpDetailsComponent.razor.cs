using AlexBlazorApp.Models;
using AlexBlazorApp.Services;
using Microsoft.AspNetCore.Components;

namespace AlexBlazorApp.Pages.EmpPages
{
    public partial class EmpDetailsComponent
    {
        [Parameter]
        public int id { get; set; }
        public Employee EmpObj { get; set; } = null;
        
        [Inject]//deont create but ask ioc containr (Service provider)
        public IService<Employee> EmpService { get; set; } //= new EmployeeService();
        protected override void OnInitialized()
        {
            Console.WriteLine($"id={id}");
            EmpObj=EmpService.GetById(id);
            base.OnInitialized();
        }
    }
}
