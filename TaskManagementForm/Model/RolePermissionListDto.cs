using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementForm.Model
{
    public class RolePermissionListDto
    {
        public int Id { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public bool Status { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public int CreatedUserId { get; set; }
        
        
        
    }
}
