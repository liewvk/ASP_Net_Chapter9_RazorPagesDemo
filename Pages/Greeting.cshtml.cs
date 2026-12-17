using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages
{
    public class GreetingModel : PageModel
    {
        public string Message { get; set; } = "";

        public void OnGet(string? name)
        {
            Message = $"Hello, {name ?? "Guest"}!";
        }
    }
}