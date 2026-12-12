namespace LocadoraGamesApp.Models
{
    public class LocacaoViewModel
    {
        public int Id { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
        public string FuncionarioNome { get; set; } = string.Empty;
        public DateTime DataLocacao { get; set; }
        public DateTime DataPrevistaDevolucao { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public int QtdItens { get; set; }
        public decimal TotalDiarias { get; set; }
    }
}
