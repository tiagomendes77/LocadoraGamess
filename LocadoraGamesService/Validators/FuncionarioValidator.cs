using FluentValidation;
using LocadoraGamesDomain;

namespace LocadoraGamesService.Validators
{
    public class FuncionarioValidator : AbstractValidator<Funcionario>
    {
        public FuncionarioValidator()
        {
            RuleFor(f => f.Nome)
                .NotEmpty().WithMessage("Nome do funcionário deve ser informado!")
                .MaximumLength(100).WithMessage("Nome deve conter no máximo 100 caracteres.");

            RuleFor(f => f.Email)
                .NotEmpty().WithMessage("E-mail do funcionário deve ser informado!")
                .EmailAddress().WithMessage("E-mail inválido!")
                .MaximumLength(150).WithMessage("E-mail deve conter no máximo 150 caracteres.");
        }
    }
}
