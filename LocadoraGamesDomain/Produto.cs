using LocadoraGamesDomain.Base;

namespace LocadoraGamesDomain
{
    public class Produto : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // JOGO ou CONSOLE
        public decimal ValorDiaria { get; set; }
    }
}
