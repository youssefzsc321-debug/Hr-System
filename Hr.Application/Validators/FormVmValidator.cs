
using FluentValidation;
using Hr.Application.ViewModels.EmployeesVM;
using Hr.Domain.Common;

namespace Hr.Application.Validators
{
    public class FormVmValidator : AbstractValidator<FormVm>
    {
        public FormVmValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("{PropertyName} is required");

            RuleFor(x => x.Address)
                .NotNull()
                .WithMessage("{PropertyName} is required");

            RuleFor(x => x.PhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} is required")
                .Matches(RegexPatterns.Phone)
                .WithMessage(Errors.PhoneRegex);

            RuleFor(x => x.Gender)
                .IsInEnum()
                .WithMessage("{PropertyName} is invalid");

            RuleFor(x => x.NationalityId)
                .GreaterThan(0)
                .WithMessage("{PropertyName} is required");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .WithMessage("{PropertyName} is required");

            RuleFor(x => x.NationalId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("{PropertyName} is required")
                .Length(14)
                .WithMessage("{PropertyName} must be exactly 14 digits")
                .Matches(@"^\d{14}$")
                .WithMessage("{PropertyName} must contain digits only");

            RuleFor(x => x.ContractDate)
                .NotEmpty()
                .WithMessage("{PropertyName} is required")
                .Must((model, ContractDate)=> model.ContractDate.Date.Year>=2008)
                .WithMessage("Please enter a valid contract date Company started in 2008.");
                
            RuleFor(x => x.DepartmentId)
                .GreaterThan(0)
                .WithMessage("{PropertyName} is required");

            RuleFor(x => x.Salary)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage("Salary must be greater than zero")
                .PrecisionScale(10, 2, false)
                .WithMessage(Errors.ValidSalary);

           

            RuleFor(x => x.DefaultCheckOut)
                .Must((model, checkOut) => checkOut > model.DefaultCheckIn)
                .WithMessage("Check-Out time must be after Check-In time.");
        }
    }
}
