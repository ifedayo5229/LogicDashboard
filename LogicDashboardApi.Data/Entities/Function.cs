using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Data.Entities
{
    public  class Function:Entity<long>
    {
    //    public long DepartmentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
