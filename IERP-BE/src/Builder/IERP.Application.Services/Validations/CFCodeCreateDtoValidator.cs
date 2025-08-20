using FluentValidation;
using IERP.Application.Dtos.Common.Inputs;
using IERP.Common.Enums;
using IERP.Services.Helpers;

namespace IERP.Application.Services.Validations
{
    public class CFCodeCreateDtoValidator : AbstractValidator<CFCodeCreateDto>
    {
        public CFCodeCreateDtoValidator()
        {
            RuleFor(model => model.No)
               .Cascade(CascadeMode.Stop)
               .NotEmpty().WithMessage("CFCode No is required.");

            RuleFor(model => model.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("CFCode Name is required.");

            RuleFor(model => model.ActionDetail)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Action Detail is required.");

            RuleFor(model => model.CFGroup).Must(value => CommonHelper.IsNullOrMatchEnumValue(typeof(CFGroup), value));
            RuleFor(model => model.CFType).Must(value => CommonHelper.IsNullOrMatchEnumValue(typeof(CFType), value));
            RuleFor(model => model.ActionType).Must(value => CommonHelper.IsNullOrMatchEnumValue(typeof(CFCodeActionType), value));
        }
    }
}
