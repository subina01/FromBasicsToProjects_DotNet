using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Task;

namespace TaskManagement.Application.Validators.Task;

public class ReviewDueDateRequestValidator : AbstractValidator<ReviewDueDateRequestDto>
{
    public ReviewDueDateRequestValidator()
    {
        RuleFor(x => x.ReviewNotes)
            .MaximumLength(1000).WithMessage("Review notes must not exceed 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.ReviewNotes));
    }
}
