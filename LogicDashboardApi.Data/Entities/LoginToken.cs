using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Data.Entities
{
    public class LoginToken : Entity<long>
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public bool IsValid { get; set; }
    }
}
