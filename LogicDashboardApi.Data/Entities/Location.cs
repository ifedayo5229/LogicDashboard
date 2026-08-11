using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Data.Entities
{
    public class Location : Entity<long>
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
