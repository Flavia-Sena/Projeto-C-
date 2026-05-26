using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaSalao.Data;
using SistemaSalao.Models;

namespace SistemaSalao.Pages_Admin_Servico
{
    public class CreateModel : PageModel
    {
        private readonly SistemaSalao.Data.ApplicationDbContext _context;

        public CreateModel(SistemaSalao.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Servico Servico { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Servicos.Add(Servico);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
