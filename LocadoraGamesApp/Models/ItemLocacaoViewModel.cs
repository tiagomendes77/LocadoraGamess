namespace LocadoraGamesApp.Models
{
    public class ItemLocacaoViewModel
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public string ProdutoTipo { get; set; } = string.Empty;
        public decimal ValorDiaria { get; set; }
    }
}
