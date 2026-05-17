namespace AlexBlazorApp.Pages
{
    public partial class FirstComponent
    {
        public string Message { get; set; }
        public FirstComponent()
        {
            Message = "Hi From C#";
        }
        public void Show(string msg)
        {
            Message += "ITI ";//cahnge variable value
            Console.WriteLine("My Frist Mesage FRom C# To Console");
        }
    }

}
