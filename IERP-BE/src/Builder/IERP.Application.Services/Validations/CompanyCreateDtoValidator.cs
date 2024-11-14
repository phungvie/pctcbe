using FluentValidation;
using IERP.Application.Dtos.Common.Inputs;

namespace IERP.Application.Services.Validations
{
    public class CompanyCreateDtoValidator : AbstractValidator<CompanyCreateDto>
    {
        public CompanyCreateDtoValidator()
        {
            RuleFor(model => model.No)
               .Cascade(CascadeMode.Stop)
               .NotEmpty().WithMessage("CompanyNo is required.");

            RuleFor(model => model.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("CompanyName is required.");
        }
    }
}
