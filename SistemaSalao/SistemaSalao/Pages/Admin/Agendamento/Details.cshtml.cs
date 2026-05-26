using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;

namespace SistemaSalao.Pages.Admin.Agendamento
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public SistemaSalao.Models.Agendamento Agendamento { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agendamento = await _context.Agendamentos
                .Include(a => a.Servico)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (agendamento == null)
            {
                return NotFound();
            }
            else
            {
                Agendamento = agendamento;
            }
            return Page();
        }
    }
}