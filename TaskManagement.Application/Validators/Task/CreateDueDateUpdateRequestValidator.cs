using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Task;

namespace TaskManagement.Application.Validators.Task;

public class CreateDueDateUpdateRequestValidator : AbstractValidator<CreateDueDateUpdateRequestDto>
{
    public CreateDueDateUpdateRequestValidator()
    {
        RuleFor(x => x.TaskId)
            .NotEmpty().WithMessage("Task ID is required.");

        RuleFor(x => x.RequestedDueDate)
            .NotEmpty().WithMessage("Requested due date is required.")
            .GreaterThan(DateTime.UtcNow).WithMessage("Requested due date must be in the future.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Reason is required for due date change request.")
            .MaximumLength(1000).WithMessage("Reason must not exceed 1000 characters.");
    }
}
