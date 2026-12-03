using ObjectVault.CleanArchitecture.Application.UseCases.CreateObject.Dtos;
using FluentValidation;

namespace ObjectVault.CleanArchitecture.Application.UseCases.CreateObject
{
    public class CreateObjectRequestValidator : AbstractValidator<CreateObjectRequest>
    {
        public CreateObjectRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.Data)
                .NotNull().WithMessage("Data object is required.");

            RuleFor(x => x.Data.Price)
                .NotEmpty().WithMessage("Price is required.")
                .When(x => x.Data != null);

            RuleFor(x => x.Data.CPUModel)
                .NotEmpty().WithMessage("CPU model is required.")
                .When(x => x.Data != null);
        }
    }
}
