using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;

namespace SistemaSalao.Pages_Admin_Horario
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Horario Horario { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Busca a regra pelo ID
            var horario = await _context.Horarios.FirstOrDefaultAsync(m => m.Id == id);

            if (horario == null)
            {
                return NotFound();
            }
            else
            {
                Horario = horario;
            }
            return Page();
        }
    }
}