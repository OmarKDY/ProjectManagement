using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.Features.Tasks.Commands.BulkUpdateTaskStatus
{
    public class BulkUpdateTaskStatusCommandValidator : AbstractValidator<BulkUpdateTaskStatusCommand>
    {
        public BulkUpdateTaskStatusCommandValidator()
        {
            RuleFor(x => x.TaskIds)
                .NotEmpty().WithMessage("At least one task ID is required")
                .Must(ids => ids.Count <= 100).WithMessage("Cannot update more than 100 tasks at once");

            RuleFor(x => x.NewStatus)
                .IsInEnum().WithMessage("Invalid task status");
        }
    }
}
