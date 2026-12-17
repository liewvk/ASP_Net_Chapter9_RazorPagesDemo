using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

public class ChooseCourseModel : PageModel
{
    [BindProperty, Required, StringLength(80)]
    public string Course { get; set; } = "";

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();
        return RedirectToPage("/Confirmation",
            new { course = Course });
    }
}

