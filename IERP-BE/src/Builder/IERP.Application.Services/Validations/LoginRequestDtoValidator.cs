using FluentValidation;
using IERP.Application.Dtos.Account;

namespace IERP.Application.Services.Validations
{
    public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestDtoValidator()
        {
            RuleFor(model => model.Username)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("User name is required.");

            RuleFor(model => model.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Password is required.");
        }
    }
}
