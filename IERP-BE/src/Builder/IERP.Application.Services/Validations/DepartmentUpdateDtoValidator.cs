using FluentValidation;
using IERP.Application.Dtos.Common.Inputs;

namespace IERP.Application.Services.Validations
{
    public class DepartmentUpdateDtoValidator : AbstractValidator<DepartmentUpdateDto>
    {
        public DepartmentUpdateDtoValidator()
        {
            RuleFor(model => model.Id)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Id is required");

            RuleFor(model => model.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("DepartmentCode is required");

            RuleFor(model => model.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("DepartmentName is required");

            RuleFor(model => model.CompanyId)
               .Cascade(CascadeMode.Stop)
               .NotEmpty().WithMessage("CompanyId is required.");
        }
    }
}
