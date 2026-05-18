using AlexBlazorApp.Models;
using AlexBlazorApp.Services;
using Microsoft.AspNetCore.Components;

namespace AlexBlazorApp.Pages.EmpPages
{
    public partial class EmpsComponent
    {
        public List<Employee>   EmpList { get; set; }
        [Inject]
        public IService<Employee>   EmpService { get; set; }
        protected override void OnInitialized()
        {
            EmpList = EmpService.GetAll();
            base.OnInitialized();
        }
    }
}
