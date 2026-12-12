using FluentValidation;
using LocadoraGamesDomain;

namespace LocadoraGamesService.Validators
{
    public class LocacaoValidator : AbstractValidator<Locacao>
    {
        public LocacaoValidator()
        {
            RuleFor(l => l.ClienteId)
                .GreaterThan(0).WithMessage("Cliente deve ser informado!");

            RuleFor(l => l.FuncionarioId)
                .GreaterThan(0).WithMessage("Funcionário deve ser informado!");

            RuleFor(l => l.DataPrevistaDevolucao.Date)
                .GreaterThanOrEqualTo(l => l.DataLocacao.Date)
                .WithMessage("Data prevista de devolução não pode ser anterior à data da locação!");

            RuleFor(l => l.DataDevolucao)
                .Must((locacao, dataDevolucao) => !dataDevolucao.HasValue || dataDevolucao.Value.Date >= locacao.DataLocacao.Date)
                .WithMessage("Data de devolução não pode ser anterior à data da locação!");

            RuleFor(l => l.Itens)
                .NotNull().WithMessage("Itens da locação devem ser informados!")
                .NotEmpty().WithMessage("A locação deve possuir pelo menos um produto!");

            RuleFor(l => l.Itens)
                .Must(itens => itens == null || itens.Select(i => i.ProdutoId).Distinct().Count() == itens.Count)
                .WithMessage("O mesmo produto não pode se repetir na mesma locação!");

            RuleForEach(l => l.Itens).SetValidator(new ItemLocacaoValidator());
        }
    }
}
