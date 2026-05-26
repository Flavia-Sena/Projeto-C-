using System;
using System.ComponentModel.DataAnnotations;

namespace SistemaSalao.Models
{
    public class Horario
    {
        public int Id { get; set; }

        [Range(0, 6)]
        public int DiaSemana { get; set; }

        public bool Trabalha { get; set; } = true;

        [DataType(DataType.Time)]
        public TimeSpan Entrada { get; set; } = new TimeSpan(9, 0, 0);

        [DataType(DataType.Time)]
        public TimeSpan Saida { get; set; } = new TimeSpan(18, 0, 0);

        [DataType(DataType.Time)]
        public TimeSpan? InicioIntervalo { get; set; } = new TimeSpan(12, 0, 0);

        [DataType(DataType.Time)]
        public TimeSpan? FimIntervalo { get; set; } = new TimeSpan(13, 0, 0);
    }
}