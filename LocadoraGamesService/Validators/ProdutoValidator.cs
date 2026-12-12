using FluentValidation;
using LocadoraGamesDomain;

namespace LocadoraGamesService.Validators
{
    public class ProdutoValidator : AbstractValidator<Produto>
    {
        public ProdutoValidator()
        {
            RuleFor(p => p.Nome)
                .NotEmpty().WithMessage("Nome do produto deve ser informado!")
                .MaximumLength(100).WithMessage("Nome deve conter no máximo 100 caracteres.");

            RuleFor(p => p.Tipo)
                .NotEmpty().WithMessage("Tipo do produto deve ser informado!")
                .Must(t => t == "JOGO" || t == "CONSOLE")
                .WithMessage("Tipo deve ser JOGO ou CONSOLE.");

            RuleFor(p => p.ValorDiaria)
                .GreaterThan(0).WithMessage("Valor da diária deve ser maior que zero!");
        }
    }
}
