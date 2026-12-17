using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages
{
    public class ConfirmationModel : PageModel
    {
        public string Course { get; set; } = "";

        public void OnGet(string? course)
        {
            Course = course ?? "No course selected";
        }
    }
}

