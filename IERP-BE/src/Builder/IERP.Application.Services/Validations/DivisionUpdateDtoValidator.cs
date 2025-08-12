using FluentValidation;
using IERP.Application.Dtos.Common.Inputs;

namespace IERP.Application.Services.Validations
{
    public class DivisionUpdateDtoValidator : AbstractValidator<DivisionUpdateDto>
    {
        public DivisionUpdateDtoValidator()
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

            RuleFor(model => model.DepartmentId)
               .Cascade(CascadeMode.Stop)
               .NotEmpty().WithMessage("DepartmentId is required.");
        }
    }
}
