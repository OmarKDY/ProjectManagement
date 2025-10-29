using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Core.Entities
{
    public class ProjectUser : BaseEntity
    {
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public virtual Project Project { get; set; }
        public virtual User User { get; set; }
    }
}
