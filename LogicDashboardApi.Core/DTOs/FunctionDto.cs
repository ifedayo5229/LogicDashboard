using LogicDashboardApi.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Dtos
{
    public class FunctionDto: BaseModel<long>
    {
     //   public long DepartmentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
