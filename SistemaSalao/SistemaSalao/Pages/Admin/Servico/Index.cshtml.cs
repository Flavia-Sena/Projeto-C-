using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaSalao.Pages.Admin.Servico
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<SistemaSalao.Models.Servico> Servico { get; set; } = default!;

        // Objeto usado para Criar/Editar no Modal
        [BindProperty]
        public SistemaSalao.Models.Servico ServicoModal { get; set; }

        public async Task OnGetAsync()
        {
            if (_context.Servicos != null)
            {
                Servico = await _context.Servicos.ToListAsync();
            }
        }

        // --- AÇÃO DE EDITAR/CRIAR ---
        public async Task<IActionResult> OnPostSalvarAsync()
        {
            if (!ModelState.IsValid)
            {
                Servico = await _context.Servicos.ToListAsync();
                return Page();
            }

            if (ServicoModal.Id == 0)
            {
                _context.Servicos.Add(ServicoModal);
            }
            else
            {
                _context.Attach(ServicoModal).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        // --- AÇÃO DE DELETAR ---
        public async Task<IActionResult> OnPostDeletarAsync(int id)
        {
            var servico = await _context.Servicos.FindAsync(id);
            if (servico != null)
            {
                _context.Servicos.Remove(servico);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}