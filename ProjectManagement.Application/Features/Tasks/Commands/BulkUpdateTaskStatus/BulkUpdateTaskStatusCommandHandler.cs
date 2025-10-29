using MediatR;
using ProjectManagement.Core.Entities;
using ProjectManagement.Core.Enums;
using ProjectManagement.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Application.Features.Tasks.Commands.BulkUpdateTaskStatus
{
    public class BulkUpdateTaskStatusCommandHandler : IRequestHandler<BulkUpdateTaskStatusCommand, BulkUpdateResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITaskUpdateHub _taskUpdateHub;

        public BulkUpdateTaskStatusCommandHandler(IUnitOfWork unitOfWork, ITaskUpdateHub taskUpdateHub)
        {
            _unitOfWork = unitOfWork;
            _taskUpdateHub = taskUpdateHub;
        }

        public async Task<BulkUpdateResult> Handle(BulkUpdateTaskStatusCommand request, CancellationToken cancellationToken)
        {
            var result = new BulkUpdateResult();
            var updatedTasks = new List<ProjectTask>();

            foreach (var taskId in request.TaskIds)
            {
                try
                {
                    var task = await _unitOfWork.TaskRepository.GetByIdAsync(taskId);
                    if (task == null)
                    {
                        result.Errors.Add($"Task with ID {taskId} not found");
                        result.FailureCount++;
                        continue;
                    }

                    // Business logic: Only allow status transition if not completed
                    if (task.Status == ProjectTaskStatus.Completed)
                    {
                        result.Errors.Add($"Task {taskId} is already completed and cannot be updated");
                        result.FailureCount++;
                        continue;
                    }

                    task.Status = request.NewStatus;
                    task.UpdatedAt = DateTime.UtcNow;
                    task.UpdatedBy = request.UpdatedBy;

                    updatedTasks.Add(task);
                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Error updating task {taskId}: {ex.Message}");
                    result.FailureCount++;
                }
            }

            if (updatedTasks.Any())
            {
                await _unitOfWork.SaveChangesAsync();

                // Send real-time update via SignalR
                await _taskUpdateHub.BulkTasksUpdated(
                    updatedTasks.Select(t => t.Id).ToList(),
                    "BulkStatusUpdate"
                );
            }

            return result;
        }
    }
}
