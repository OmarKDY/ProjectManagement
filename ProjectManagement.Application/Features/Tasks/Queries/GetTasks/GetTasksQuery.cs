using MediatR;
using ProjectManagement.Core.Enums;
using ProjectManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.Features.Tasks.Queries.GetTasks
{
    public class GetTasksQuery : IRequest<List<TaskDto>>
    {
    }

    public class TaskDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int AssignedTo { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime DueDate { get; set; }
        public ProjectTaskStatus Status { get; set; }
        public string ProjectName { get; set; }
        public string AssignedUserName { get; set; }
    }

    public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, List<TaskDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetTasksQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TaskDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
        {
            var tasks = await _unitOfWork.TaskRepository.GetAllAsync();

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
