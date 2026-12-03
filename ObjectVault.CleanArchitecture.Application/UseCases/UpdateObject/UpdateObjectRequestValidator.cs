using ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject.Dtos;
using FluentValidation;


namespace ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject
{
    public class UpdateObjectRequestValidator : AbstractValidator<UpdateObjectRequest>
    {
        public UpdateObjectRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.Data)
                .NotNull().WithMessage("Data object is required.");

            RuleFor(x => x.Data.Price)
                .NotNull().WithMessage("Price is required.")
                .When(x => x.Data != null);

            RuleFor(x => x.Data.CPUModel)
                .NotNull().WithMessage("CPU model is required.")
                .When(x => x.Data != null);
        }
    }
}
