using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaSalao.Pages
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class MeusAgendamentosModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MeusAgendamentosModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Agendamento> ListaAgendamentos { get; set; } = new List<Agendamento>();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return;

            ListaAgendamentos = await _context.Agendamentos
                .Include(a => a.Servico)
                .Where(a => a.UsuarioId == user.Id)
                .OrderByDescending(a => a.DataHoraInicio)
                .ToListAsync();
        }

        // FUNÇÃO DE CANCELAR
        public async Task<IActionResult> OnPostCancelarAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage();

            var agendamento = await _context.Agendamentos
                .FirstOrDefaultAsync(a => a.Id == id && a.UsuarioId == user.Id);

            if (agendamento != null && agendamento.Status != "Cancelado")
            {
                agendamento.Status = "Cancelado";
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}