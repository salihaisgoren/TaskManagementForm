using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementForm.Model
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public bool Status { get; set; }
        public string Description { get; set; }
        public int CreatedUserId { get; set; }
      //  public string ProjectName { get; set; }
        public int ProjectId { get; set; }
        public int AuthorId { get; set; }
        public int AssignedId { get; set; }
    }
}
