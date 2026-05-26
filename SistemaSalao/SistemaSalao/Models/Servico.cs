namespace SistemaSalao.Models
{
    public class Servico
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string? Descricao { get; set; }
        public int Duracao { get; set; } // em minutos
        public decimal Preco { get; set; }
    }
}