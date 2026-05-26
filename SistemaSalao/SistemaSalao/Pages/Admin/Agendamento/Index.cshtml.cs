using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;
using Microsoft.AspNetCore.Mvc.Rendering; 

namespace SistemaSalao.Pages.Admin.Agendamento
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<SistemaSalao.Models.Agendamento> Agendamento { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Agendamentos != null)
            {
                // Busca os agendamentos e inclui os dados do Serviço
                Agendamento = await _context.Agendamentos
                    .Include(a => a.Servico)
                    .OrderByDescending(a => a.DataHoraInicio)
                    .ToListAsync();
            }

            // Carrega a lista de serviços para preencher a "gaveta" (select) do Modal de Editar
            ViewData["ServicoId"] = new SelectList(_context.Servicos, "Id", "Nome");
        }

        // Função para EXCLUIR (Chamada pelo Modal de Excluir)
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);

            if (agendamento != null)
            {
                _context.Agendamentos.Remove(agendamento);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

    
        public async Task<IActionResult> OnPostEditarAsync(int id, int servicoId, string nome, string telefone, string status)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);

            if (agendamento != null)
            {
                agendamento.ServicoId = servicoId;
                agendamento.NomeCliente = nome;
                agendamento.TelefoneCliente = telefone;
                agendamento.Status = status;

                
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}