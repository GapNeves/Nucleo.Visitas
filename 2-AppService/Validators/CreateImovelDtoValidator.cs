using FluentValidation;
using Nucleo.Visitas.AppService.DTOs;

namespace Nucleo.Visitas.AppService.Validators
{
    public class CreateImovelDtoValidator : AbstractValidator<CreateImovelDto>
    {
        public CreateImovelDtoValidator()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("Título é obrigatório.")
                .MaximumLength(150).WithMessage("Título não pode exceder 150 caracteres.");

            RuleFor(x => x.Endereco)
                .NotEmpty().WithMessage("Endereço é obrigatório.");

            RuleFor(x => x.Cidade)
                .NotEmpty().WithMessage("Cidade é obrigatória.");

            RuleFor(x => x.Preco)
                .GreaterThan(0).WithMessage("Preço deve ser maior que zero.");
        }
    }
}
