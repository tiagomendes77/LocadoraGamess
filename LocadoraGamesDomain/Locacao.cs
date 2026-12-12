using LocadoraGamesDomain.Base;

namespace LocadoraGamesDomain
{
    public class Locacao : BaseEntity
    {
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public int FuncionarioId { get; set; }
        public Funcionario? Funcionario { get; set; }

        public DateTime DataLocacao { get; set; }
        public DateTime DataPrevistaDevolucao { get; set; }
        public DateTime? DataDevolucao { get; set; }

        public List<ItemLocacao> Itens { get; set; } = new();
    }
}
