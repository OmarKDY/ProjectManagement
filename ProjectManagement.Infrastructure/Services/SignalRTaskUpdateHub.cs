using Microsoft.AspNetCore.SignalR;
using ProjectManagement.Core.Interfaces;
using ProjectManagement.Infrastructure.Hubs;

namespace ProjectManagement.Infrastructure.Services
{
    public class SignalRTaskUpdateHub : ITaskUpdateHub
    {
        private readonly IHubContext<TaskUpdateHub> _hubContext;

        public SignalRTaskUpdateHub(IHubContext<TaskUpdateHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task TaskUpdated(int taskId, string updateType)
        {
            // Send to specific task group
            await _hubContext.Clients.Group($"task-{taskId}").SendAsync("TaskUpdated", taskId, updateType);
            // Send to all connected clients
            await _hubContext.Clients.All.SendAsync("TaskUpdated", taskId, updateType);
        }

        public async Task BulkTasksUpdated(List<int> taskIds, string updateType)
        {
            foreach (var taskId in taskIds)
            {
                await _hubContext.Clients.Group($"task-{taskId}").SendAsync("TaskUpdated", taskId, updateType);
            }
            // Send bulk update notification to all clients
            await _hubContext.Clients.All.SendAsync("BulkTasksUpdated", taskIds, updateType);
        }
    }
}