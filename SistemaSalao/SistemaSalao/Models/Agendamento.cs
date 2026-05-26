using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaSalao.Models
{
    public class Agendamento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        public string NomeCliente { get; set; }

        [Required(ErrorMessage = "O telefone é obrigatório")]
        public string TelefoneCliente { get; set; }

        public string? EmailCliente { get; set; }

        public int ServicoId { get; set; }
        public virtual Servico? Servico { get; set; }

        public string? UsuarioId { get; set; } 

        [ForeignKey("UsuarioId")]
        public virtual ApplicationUser? Usuario { get; set; } 

        [Required]
        public DateTime DataHoraInicio { get; set; }

        public DateTime DataHoraFim { get; set; }

        public string Status { get; set; } = "Confirmado";
    }
}