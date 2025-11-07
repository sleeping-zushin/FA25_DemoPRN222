using BusinessLayer.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FA25_DemoPRN222.Pages
{
    public class LoginModel : PageModel
    {
        PantherAccountService accountService = new PantherAccountService();
        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }
        public string ErrorMessage { get; set; } = "";
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            
            var account = accountService.Login(Username, Password);


            if (account != null)
            {
                // Login successful, redirect to a protected page or dashboard
                return RedirectToPage("/PantherProfileView/Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid username or password.";

                // Login failed, show error message
                ModelState.AddModelError("LoginError", "Invalid username or password.");
                return Page();
            }
        }
    }
}
