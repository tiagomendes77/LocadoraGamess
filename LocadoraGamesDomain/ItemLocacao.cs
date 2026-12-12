using LocadoraGamesDomain.Base;

namespace LocadoraGamesDomain
{
    public class ItemLocacao : BaseEntity
    {
        public int LocacaoId { get; set; }
        public Locacao? Locacao { get; set; }

        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }

        public decimal ValorDiaria { get; set; }
    }
}
