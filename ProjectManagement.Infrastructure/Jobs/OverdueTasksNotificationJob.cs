using Hangfire;
using Microsoft.Extensions.Logging;
using ProjectManagement.Core.Interfaces;
using ProjectManagement.Core.Entities;
using ProjectManagement.Core.Enums;

namespace ProjectManagement.Infrastructure.Jobs
{
    public class OverdueTasksNotificationJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OverdueTasksNotificationJob> _logger;

        public OverdueTasksNotificationJob(IUnitOfWork unitOfWork, ILogger<OverdueTasksNotificationJob> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [AutomaticRetry(Attempts = 3)]
        public async Task SendOverdueTaskNotifications()
        {
            _logger.LogInformation("Starting overdue tasks notification job");

            var overdueTasks = await _unitOfWork.TaskRepository.GetAsync(t =>
                t.DueDate < DateTime.Today &&
                t.Status != ProjectTaskStatus.Completed &&
                t.Status != ProjectTaskStatus.Cancelled);

            _logger.LogInformation("Found {Count} overdue tasks", overdueTasks.Count);

            foreach (var task in overdueTasks)
            {
                try
                {
                    // ✅ FIXED: No need to parse since AssignedTo is now int
                    var user = await _unitOfWork.UserRepository.GetByIdAsync(task.AssignedTo);

                    if (user != null)
                    {
                        // In a real application, you would send an email here
                        // For now, we'll just log it
                        _logger.LogWarning("OVERDUE TASK: Task '{TaskTitle}' (ID: {TaskId}) assigned to {UserName} is overdue. Due date: {DueDate}",
                            task.Title, task.Id, user.Username, task.DueDate);

                        _logger.LogInformation("Sent overdue notification for task {TaskId} to {Email}", task.Id, user.Email);
                    }
                    else
                    {
                        _logger.LogWarning("User not found for task {TaskId} (AssignedTo: {AssignedTo})", task.Id, task.AssignedTo);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending notification for task {TaskId}", task.Id);
                }
            }

            _logger.LogInformation("Completed overdue tasks notification job");
        }
    }
}