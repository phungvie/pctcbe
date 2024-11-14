using FluentValidation;
using IERP.Application.Dtos.Common.Inputs;

namespace IERP.Application.Services.Validations
{
    public class CompanyUpdateDtoValidator : AbstractValidator<CompanyUpdateDto>
    {
        public CompanyUpdateDtoValidator()
        {
            RuleFor(model => model.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Id is required");

            RuleFor(model => model.No)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("CompanyNo is required");

            RuleFor(model => model.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("CompanyName is required");
        }
    }
}
