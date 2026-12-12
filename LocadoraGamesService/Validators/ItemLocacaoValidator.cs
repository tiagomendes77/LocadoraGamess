using FluentValidation;
using LocadoraGamesDomain;

namespace LocadoraGamesService.Validators
{
    public class ItemLocacaoValidator : AbstractValidator<ItemLocacao>
    {
        public ItemLocacaoValidator()
        {
            RuleFor(i => i.ProdutoId)
                .GreaterThan(0).WithMessage("Produto do item deve ser informado!");

            RuleFor(i => i.ValorDiaria)
                .GreaterThan(0).WithMessage("Valor da diária do item deve ser maior que zero!");
        }
    }
}
