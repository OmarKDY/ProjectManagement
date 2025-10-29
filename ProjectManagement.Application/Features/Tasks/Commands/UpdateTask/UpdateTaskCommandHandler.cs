using MediatR;
using ProjectManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.Features.Tasks.Commands.UpdateTask
{
    public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITaskUpdateHub _taskUpdateHub;

        public UpdateTaskCommandHandler(IUnitOfWork unitOfWork, ITaskUpdateHub taskUpdateHub)
        {
            _unitOfWork = unitOfWork;
            _taskUpdateHub = taskUpdateHub;
        }

        public async Task Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _unitOfWork.TaskRepository.GetByIdAsync(request.Id);
            if (task == null)
                throw new Exception($"Task with ID {request.Id} not found");

            task.Title = request.Title;
            task.Description = request.Description;
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;
            task.Status = request.Status;
            task.UpdatedBy = request.UpdatedBy;
            task.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.TaskRepository.UpdateAsync(task);

            // Send real-time update via SignalR
            await _taskUpdateHub.TaskUpdated(task.Id, "TaskUpdated");
        }
    }
}
