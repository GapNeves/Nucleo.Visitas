using FluentValidation;
using Nucleo.Visitas.AppService.DTOs;

namespace Nucleo.Visitas.AppService.Validators
{
    public class CreateVisitaDtoValidator : AbstractValidator<CreateVisitaDto>
    {
        public CreateVisitaDtoValidator()
        {
            RuleFor(x => x.ClienteId)
                .GreaterThan(0)
                .WithMessage("ClienteId deve ser maior que zero.");

            RuleFor(x => x.ImovelId)
                .GreaterThan(0)
                .WithMessage("ImovelId deve ser maior que zero.");

            RuleFor(x => x.DataHora)
                .GreaterThan(DateTime.UtcNow)
                .WithMessage("Data/Hora não pode ser no passado.");

            RuleFor(x => x.Observacao)
                .MaximumLength(500)
                .WithMessage("Observações não podem exceder 500 caracteres.");
        }
    }
}
