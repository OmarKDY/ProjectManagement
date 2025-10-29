using MediatR;
using ProjectManagement.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.Features.Tasks.Commands.BulkUpdateTaskStatus
{
    public class BulkUpdateTaskStatusCommand : IRequest<BulkUpdateResult>
    {
        public List<int> TaskIds { get; set; } = new List<int>();
        public ProjectTaskStatus NewStatus { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public class BulkUpdateResult
    {
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
