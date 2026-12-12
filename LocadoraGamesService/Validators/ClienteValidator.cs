using FluentValidation;
using LocadoraGamesDomain;

namespace LocadoraGamesService.Validators
{
    public class ClienteValidator : AbstractValidator<Cliente>
    {
        public ClienteValidator()
        {
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("Nome do cliente deve ser informado!")
                .MaximumLength(100).WithMessage("Nome deve conter no máximo 100 caracteres.");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("E-mail do cliente deve ser informado!")
                .EmailAddress().WithMessage("E-mail inválido!")
                .MaximumLength(150).WithMessage("E-mail deve conter no máximo 150 caracteres.");

            RuleFor(c => c.Telefone)
                .MaximumLength(20).WithMessage("Telefone deve conter no máximo 20 caracteres.")
                .When(c => !string.IsNullOrWhiteSpace(c.Telefone));
        }
    }
}
