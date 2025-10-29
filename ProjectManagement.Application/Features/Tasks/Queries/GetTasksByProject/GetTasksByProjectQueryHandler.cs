using MediatR;
using ProjectManagement.Application.Features.Tasks.Queries.GetTasks;
using ProjectManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.Features.Tasks.Queries.GetTasksByProject
{
    public class GetTasksByProjectQueryHandler : IRequestHandler<GetTasksByProjectQuery, List<TaskDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTasksByProjectQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TaskDto>> Handle(GetTasksByProjectQuery request, CancellationToken cancellationToken)
        {
            var tasks = await _unitOfWork.TaskRepository.GetAsync(t => t.ProjectId == request.ProjectId);

            return tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                ProjectId = t.ProjectId,
                Title = t.Title,
                Description = t.Description,
                AssignedTo = t.AssignedTo,
                Priority = t.Priority,
                DueDate = t.DueDate,
                Status = t.Status,
                ProjectName = t.Project?.Name
            }).ToList();
        }
    }
}
