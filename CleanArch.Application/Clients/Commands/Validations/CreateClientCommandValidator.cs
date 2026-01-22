using FluentValidation;

namespace CleanArch.Application.Clients.Commands.Validations
{
    public class CreateClientCommandValidator : AbstractValidator<CreateClientCommand>
    {
        public CreateClientCommandValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name connot be empty")
                .Length(2, 150).WithMessage("Name must be between 2 and 150 characters");
            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email connot be empty")
                .EmailAddress().WithMessage("Invalid email format");
            RuleFor(c => c.Phone)
                .NotEmpty().WithMessage("Phone connot be empty")
                .Length(10, 15).WithMessage("Phone must be between 10 and 15 characters");
        }
    }
}
