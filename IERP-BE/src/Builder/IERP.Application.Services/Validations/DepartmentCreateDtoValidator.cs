using FluentValidation;
using IERP.Application.Dtos.Common.Inputs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IERP.Application.Services.Validations
{
    public class DepartmentCreateDtoValidator : AbstractValidator<DepartmentCreateDto>
    {
        public DepartmentCreateDtoValidator() {
            RuleFor(model => model.Code)
               .Cascade(CascadeMode.Stop)
               .NotEmpty().WithMessage("DepartmentCode is required.");

            RuleFor(model => model.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("DepartmentName is required.");

            RuleFor(model => model.CompanyId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("CompanyId is required.");
        }
    }
}
