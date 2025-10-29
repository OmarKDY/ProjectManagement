using ProjectManagement.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskStatus = ProjectManagement.Core.Enums.ProjectTaskStatus;

namespace ProjectManagement.Core.Entities
{
    public class ProjectTask : BaseEntity
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int AssignedTo { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime DueDate { get; set; }
        public ProjectTaskStatus Status { get; set; }

        public virtual Project Project { get; set; }
        public virtual User User { get; set; }
    }
}
