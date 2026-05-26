using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace SistemaSalao.Pages.Admin.Horario
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public List<SistemaSalao.Models.Horario> HorariosSemana { get; set; } = new();

        public string MensagemSucesso { get; set; }

        public async Task OnGetAsync()
        {
            var regras = await _context.Horarios.OrderBy(h => h.DiaSemana).ToListAsync();

       
            if (regras.Count > 7)
            {
                _context.Horarios.RemoveRange(regras);
                await _context.SaveChangesAsync();
                regras.Clear(); 
            }

            // Se a tabela estiver vazia, cria os 7 dias
            if (regras.Count < 7)
            {
                for (int i = 0; i <= 6; i++)
                {
                    if (!regras.Any(r => r.DiaSemana == i))
                    {
                        var novoDia = new SistemaSalao.Models.Horario
                        {
                            DiaSemana = i,
                            Trabalha = (i >= 1 && i <= 5),
                            Entrada = new TimeSpan(9, 0, 0),
                            Saida = new TimeSpan(18, 0, 0)
                        };
                        _context.Horarios.Add(novoDia);
                    }
                }
                await _context.SaveChangesAsync();

                regras = await _context.Horarios.OrderBy(h => h.DiaSemana).ToListAsync();
            }

            HorariosSemana = regras;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HorariosSemana != null)
            {
                foreach (var item in HorariosSemana)
                {
                    var regraBanco = await _context.Horarios.FindAsync(item.Id);
                    if (regraBanco != null)
                    {
                        regraBanco.Trabalha = item.Trabalha;
                        regraBanco.Entrada = item.Entrada;
                        regraBanco.Saida = item.Saida;
                        regraBanco.InicioIntervalo = item.InicioIntervalo;
                        regraBanco.FimIntervalo = item.FimIntervalo;
                    }
                }
                await _context.SaveChangesAsync();
                MensagemSucesso = "Disponibilidade atualizada com sucesso!";
            }
            return RedirectToPage();
        }
    }
}