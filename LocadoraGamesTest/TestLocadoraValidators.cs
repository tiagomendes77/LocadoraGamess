using LocadoraGamesDomain;
using LocadoraGamesService.Validators;

namespace LocadoraGamesTest
{
    [TestClass]
    public sealed class TestLocadoraValidators
    {
        [TestMethod]
        public void ProdutoTipoInvalidoDeveFalhar()
        {
            var validator = new ProdutoValidator();
            var produto = new Produto
            {
                Nome = "Produto Invalido",
                Tipo = "OUTRO",
                ValorDiaria = 10.00m
            };

            Assert.IsFalse(validator.Validate(produto).IsValid);
        }

        [TestMethod]
        public void ProdutoValidoDevePassar()
        {
            var validator = new ProdutoValidator();
            var produto = new Produto
            {
                Nome = "PlayStation 5",
                Tipo = "CONSOLE",
                ValorDiaria = 35.00m
            };

            Assert.IsTrue(validator.Validate(produto).IsValid);
        }

        [TestMethod]
        public void LocacaoSemItensOuComProdutoDuplicadoDeveFalhar()
        {
            var validator = new LocacaoValidator();

            var semItens = new Locacao
            {
                ClienteId = 1,
                FuncionarioId = 1,
                DataLocacao = DateTime.Today,
                DataPrevistaDevolucao = DateTime.Today.AddDays(2),
                Itens = new List<ItemLocacao>()
            };
            Assert.IsFalse(validator.Validate(semItens).IsValid);

            var duplicado = new Locacao
            {
                ClienteId = 1,
                FuncionarioId = 1,
                DataLocacao = DateTime.Today,
                DataPrevistaDevolucao = DateTime.Today.AddDays(2),
                Itens = new List<ItemLocacao>
                {
                    new() { ProdutoId = 1, ValorDiaria = 8.50m },
                    new() { ProdutoId = 1, ValorDiaria = 8.50m }
                }
            };
            Assert.IsFalse(validator.Validate(duplicado).IsValid);
        }

        [TestMethod]
        public void LocacaoValidaDevePassar()
        {
            var validator = new LocacaoValidator();

            var valida = new Locacao
            {
                ClienteId = 1,
                FuncionarioId = 1,
                DataLocacao = DateTime.Today,
                DataPrevistaDevolucao = DateTime.Today.AddDays(3),
                Itens = new List<ItemLocacao>
                {
                    new() { ProdutoId = 1, ValorDiaria = 8.50m },
                    new() { ProdutoId = 5, ValorDiaria = 35.00m }
                }
            };

            Assert.IsTrue(validator.Validate(valida).IsValid);
        }
    }
}
