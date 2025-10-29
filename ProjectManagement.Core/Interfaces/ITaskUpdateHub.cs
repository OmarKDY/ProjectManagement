using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Core.Interfaces
{
    public interface ITaskUpdateHub
    {
        Task TaskUpdated(int taskId, string updateType);
        Task BulkTasksUpdated(List<int> taskIds, string updateType);
    }
}
