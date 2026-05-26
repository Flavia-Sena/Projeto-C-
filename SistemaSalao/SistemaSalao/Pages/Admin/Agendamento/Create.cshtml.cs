using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaSalao.Pages.Admin.Agendamento
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public SistemaSalao.Models.Agendamento Agendamento { get; set; } = default!;

        // Usado para receber a data+hora combinada do JavaScript
        [BindProperty]
        public DateTime DataHoraSelecionada { get; set; }

        public string MensagemErro { get; set; }
        public List<object> ServicosJson { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var servicos = await _context.Servicos.ToListAsync();
            ViewData["ServicoId"] = new SelectList(servicos, "Id", "Nome");

            // JSON para o JavaScript saber preço e duração
            ServicosJson = servicos.Select(s => new
            {
                id = s.Id,
                nome = s.Nome,
                duracao = s.Duracao,
                preco = s.Preco
            }).Cast<object>().ToList();

            return Page();
        }

        // --- A LÓGICA INTELIGENTE ESTÁ AQUI ---
        public async Task<JsonResult> OnGetHorariosDisponiveisAsync(string data, int servicoId)
        {
            if (!DateTime.TryParse(data, out var diaSelecionado))
                return new JsonResult(new List<object>());

            var servico = await _context.Servicos.FindAsync(servicoId);
            if (servico == null) return new JsonResult(new List<object>());

            // 1. Descobrir dia da semana (0=Dom, 1=Seg...)
            int diaSemana = (int)diaSelecionado.DayOfWeek;

            // 2. Buscar a regra de trabalho para esse dia
            var regra = await _context.Horarios.FirstOrDefaultAsync(h => h.DiaSemana == diaSemana);

            // Se não trabalha ou não achou regra, retorna vazio
            if (regra == null || !regra.Trabalha)
                return new JsonResult(new List<object>());

            // 3. Buscar agendamentos JÁ FEITOS nesse dia para não encavalar
            var agendamentosExistentes = await _context.Agendamentos
                .Where(a => a.DataHoraInicio.Date == diaSelecionado.Date && a.Status != "Cancelado")
                .ToListAsync();

            // 4. Gerar slots de tempo (de 30 em 30 min)
            var horariosLivres = new List<string>();

            // Começa no horário de entrada
            TimeSpan tempoAtual = regra.Entrada;

            // Loop até o horário de saída
            while (tempoAtual.Add(TimeSpan.FromMinutes(servico.Duracao)) <= regra.Saida)
            {
                // Pula horário de almoço se houver
                bool ehAlmoco = false;
                if (regra.InicioIntervalo.HasValue && regra.FimIntervalo.HasValue)
                {
                    // Se o serviço começa DENTRO do almoço ou TERMINA DENTRO do almoço
                    if (tempoAtual >= regra.InicioIntervalo && tempoAtual < regra.FimIntervalo)
                        ehAlmoco = true;
                }

                if (!ehAlmoco)
                {
                    // Verifica colisão com agendamentos existentes
                    DateTime slotInicio = diaSelecionado.Date.Add(tempoAtual);
                    DateTime slotFim = slotInicio.AddMinutes(servico.Duracao);

                    bool colide = agendamentosExistentes.Any(a =>
                        (slotInicio >= a.DataHoraInicio && slotInicio < a.DataHoraFim) || // Começa no meio de outro
                        (slotFim > a.DataHoraInicio && slotFim <= a.DataHoraFim) ||       // Termina no meio de outro
                        (slotInicio <= a.DataHoraInicio && slotFim >= a.DataHoraFim)      // Engole outro
                    );

                    if (!colide)
                    {
                        horariosLivres.Add(tempoAtual.ToString(@"hh\:mm"));
                    }
                }

                // Avança 30 minutos (ou o tempo que você preferir de intervalo entre slots)
                tempoAtual = tempoAtual.Add(TimeSpan.FromMinutes(30));
            }

            return new JsonResult(horariosLivres);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (DataHoraSelecionada == DateTime.MinValue)
            {
                ModelState.AddModelError("", "Selecione um horário.");
                return await OnGetAsync(); // Recarrega a página
            }

            // Busca o serviço para saber a duração
            var servico = await _context.Servicos.FindAsync(Agendamento.ServicoId);
            if (servico == null) return Page();

            // Preenche os dados automáticos
            Agendamento.DataHoraInicio = DataHoraSelecionada;
            Agendamento.DataHoraFim = DataHoraSelecionada.AddMinutes(servico.Duracao);

            // Validação final de backend (segurança dupla)
            // ... (podemos adicionar verificação de colisão aqui também)

            _context.Agendamentos.Add(Agendamento);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}