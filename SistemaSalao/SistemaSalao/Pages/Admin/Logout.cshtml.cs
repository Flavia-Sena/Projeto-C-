using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SistemaSalao.Pages.Admin
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Limpa a sessão
            HttpContext.Session.Clear();

            // Redireciona para o login
            return RedirectToPage("/Admin/Login");
        }
    }
}