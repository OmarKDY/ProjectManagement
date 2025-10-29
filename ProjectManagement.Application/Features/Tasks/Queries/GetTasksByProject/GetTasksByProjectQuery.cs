using MediatR;
using ProjectManagement.Application.Features.Tasks.Queries.GetTasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.Features.Tasks.Queries.GetTasksByProject
{
    public class GetTasksByProjectQuery : IRequest<List<TaskDto>>
    {
        public int ProjectId { get; set; }
    }
}
