using Microsoft.AspNetCore.Identity;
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

namespace SistemaSalao.Pages
{
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class AgendarModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AgendarModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Agendamento Agendamento { get; set; } = new();

        [BindProperty]
        public DateTime DataHoraSelecionada { get; set; }

        public List<object> ServicosJson { get; set; } = new();

        public async Task OnGetAsync(int? id)
        {
            var servicos = await _context.Servicos.ToListAsync();
            ServicosJson = servicos.Select(s => new {
                id = s.Id,
                nome = s.Nome,
                duracao = s.Duracao,
                preco = s.Preco
            }).Cast<object>().ToList();

            if (id.HasValue)
            {
                var user = await _userManager.GetUserAsync(User);
                var agendamentoExistente = await _context.Agendamentos
                    .FirstOrDefaultAsync(a => a.Id == id && a.UsuarioId == user.Id);

                if (agendamentoExistente != null)
                {
                    Agendamento = agendamentoExistente;
                    DataHoraSelecionada = agendamentoExistente.DataHoraInicio;
                }
            }
        }

        public async Task<JsonResult> OnGetHorariosDisponiveisAsync(string data, int servicoId)
        {
            
            if (!DateTime.TryParse(data, out var diaSelecionado)) return new JsonResult(new List<object>());
            var servico = await _context.Servicos.FindAsync(servicoId);
            if (servico == null) return new JsonResult(new List<object>());

            int diaSemana = (int)diaSelecionado.DayOfWeek;
            var regra = await _context.Horarios.FirstOrDefaultAsync(h => h.DiaSemana == diaSemana);
            if (regra == null || !regra.Trabalha) return new JsonResult(new List<object>());

            var agendamentosExistentes = await _context.Agendamentos
                .Where(a => a.DataHoraInicio.Date == diaSelecionado.Date && a.Status != "Cancelado")
                .ToListAsync();

            var horariosLivres = new List<string>();
            TimeSpan tempoAtual = regra.Entrada;

            while (tempoAtual.Add(TimeSpan.FromMinutes(servico.Duracao)) <= regra.Saida)
            {
                bool ehAlmoco = false;
                if (regra.InicioIntervalo.HasValue && regra.FimIntervalo.HasValue)
                {
                    if (tempoAtual >= regra.InicioIntervalo && tempoAtual < regra.FimIntervalo) ehAlmoco = true;
                }

                if (!ehAlmoco)
                {
                    DateTime slotInicio = diaSelecionado.Date.Add(tempoAtual);
                    DateTime slotFim = slotInicio.AddMinutes(servico.Duracao);

                    bool colide = agendamentosExistentes.Any(a =>
                        (slotInicio >= a.DataHoraInicio && slotInicio < a.DataHoraFim) ||
                        (slotFim > a.DataHoraInicio && slotFim <= a.DataHoraFim) ||
                        (slotInicio <= a.DataHoraInicio && slotFim >= a.DataHoraFim)
                    );

                    
                    if (!colide) horariosLivres.Add(tempoAtual.ToString(@"hh\:mm"));
                }
                tempoAtual = tempoAtual.Add(TimeSpan.FromMinutes(30));
            }
            return new JsonResult(horariosLivres);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login", new { area = "Identity" });

            var servico = await _context.Servicos.FindAsync(Agendamento.ServicoId);
            if (servico == null) return Page();

            if (Agendamento.Id > 0)
            {
                var agendamentoDb = await _context.Agendamentos.FindAsync(Agendamento.Id);

                if (agendamentoDb == null || agendamentoDb.UsuarioId != user.Id) return RedirectToPage("/Index");

                agendamentoDb.ServicoId = Agendamento.ServicoId;
                agendamentoDb.DataHoraInicio = DataHoraSelecionada;
                agendamentoDb.DataHoraFim = DataHoraSelecionada.AddMinutes(servico.Duracao);
                agendamentoDb.Status = "Confirmado";

                _context.Agendamentos.Update(agendamentoDb);
            }
            else
            {
                Agendamento.UsuarioId = user.Id;
                Agendamento.NomeCliente = user.NomeCompleto;
                Agendamento.TelefoneCliente = user.PhoneNumber ?? "Não informado";
                Agendamento.EmailCliente = user.Email;
                Agendamento.DataHoraInicio = DataHoraSelecionada;
                Agendamento.DataHoraFim = DataHoraSelecionada.AddMinutes(servico.Duracao);
                Agendamento.Status = "Pendente";

                _context.Agendamentos.Add(Agendamento);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/MeusAgendamentos");
        }
    }
}