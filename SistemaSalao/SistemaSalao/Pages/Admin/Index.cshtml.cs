using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaSalao.Pages.Admin
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public int AgendamentosHoje { get; set; }
        public int AgendamentosSemana { get; set; }
        public int AgendamentosPendentes { get; set; }
        public int TotalServicos { get; set; }
        public List<SistemaSalao.Models.Agendamento> ProximosAgendamentos { get; set; } = new();
        public async Task OnGetAsync()
        {
            var hoje = DateTime.Today;
            var fimSemana = hoje.AddDays(7);

            // 1. Conta quantos são HOJE
            AgendamentosHoje = await _context.Agendamentos
                .CountAsync(a => a.DataHoraInicio.Date == hoje && a.Status != "Cancelado");

            // 2. Conta confirmados desta SEMANA
            AgendamentosSemana = await _context.Agendamentos
                .CountAsync(a => a.DataHoraInicio >= hoje && a.DataHoraInicio <= fimSemana && a.Status == "Confirmado");

            // 3. Conta quantos estão PENDENTES
            AgendamentosPendentes = await _context.Agendamentos
                .CountAsync(a => a.Status == "Pendente");

            // 4. Total de Serviços no cadastro
            TotalServicos = await _context.Servicos.CountAsync();

            // 5. Busca a lista dos próximos 5 agendamentos para a tabela
            ProximosAgendamentos = await _context.Agendamentos
                .Include(a => a.Servico)
                .Where(a => a.DataHoraInicio >= DateTime.Now && a.Status != "Cancelado")
                .OrderBy(a => a.DataHoraInicio)
                .Take(5)
                .ToListAsync();
        }
    }
}