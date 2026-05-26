using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SistemaSalao.Data;
using SistemaSalao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SistemaSalao.Pages
{
    public class ServicosModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ServicosModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Servico> ListaServicos { get; set; } = new List<Servico>();

        public async Task OnGetAsync()
        {
            ListaServicos = await _context.Servicos.ToListAsync();
        }
    }
}