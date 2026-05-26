using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SistemaSalao.Filters
{
    public class AdminAuthorizationFilter : IPageFilter
    {
        public void OnPageHandlerSelected(PageHandlerSelectedContext context)
        {
        }

        public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            var path = context.HttpContext.Request.Path.Value;

            // Permite acesso às páginas de Login e Logout
            if (path != null && (path.Contains("/Admin/Login") || path.Contains("/Admin/Logout")))
            {
                return;
            }

            var usuarioLogado = context.HttpContext.Session.GetString("UsuarioLogado");

            if (string.IsNullOrEmpty(usuarioLogado))
            {
                context.Result = new RedirectToPageResult("/Admin/Login");
            }
        }

        public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
        {
        }
    }
}