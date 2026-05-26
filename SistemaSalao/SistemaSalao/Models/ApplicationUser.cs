using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SistemaSalao.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string NomeCompleto { get; set; }

    }
}