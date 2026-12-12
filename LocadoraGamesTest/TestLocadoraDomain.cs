using System.Text.Json;
using LocadoraGamesDomain;

namespace LocadoraGamesTest
{
    [TestClass]
    public sealed class TestLocadoraDomain
    {
        private static JsonSerializerOptions OptionsJson() => new() { WriteIndented = true };

        [TestMethod]
        public void TestCliente()
        {
            var cliente = new Cliente
            {
                Id = 1,
                Nome = "Ana Martins",
                Email = "ana@email.com",
                Telefone = "(18) 99111-1111"
            };

            var json = JsonSerializer.Serialize(cliente, OptionsJson());
            Assert.IsFalse(string.IsNullOrWhiteSpace(json));
        }

        [TestMethod]
        public void TestProduto()
        {
            var produto = new Produto
            {
                Id = 1,
                Nome = "FIFA 25",
                Tipo = "JOGO",
                ValorDiaria = 8.50m
            };

            var json = JsonSerializer.Serialize(produto, OptionsJson());
            Assert.IsFalse(string.IsNullOrWhiteSpace(json));
        }

        [TestMethod]
        public void TestLocacao()
        {
            var locacao = new Locacao
            {
                Id = 1,
                ClienteId = 1,
                FuncionarioId = 1,
                DataLocacao = new DateTime(2026, 10, 1),
                DataPrevistaDevolucao = new DateTime(2026, 10, 4),
                Itens = new List<ItemLocacao>
                {
                    new() { Id = 1, ProdutoId = 1, ValorDiaria = 8.50m }
                }
            };

            var json = JsonSerializer.Serialize(locacao, OptionsJson());
            Assert.IsFalse(string.IsNullOrWhiteSpace(json));
        }
    }
}
