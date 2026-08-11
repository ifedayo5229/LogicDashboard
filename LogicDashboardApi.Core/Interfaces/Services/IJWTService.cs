using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Interfaces.Services
{
    public interface IJWTService
    {
        string GenerateToken(AppUserDto users);
    }
}
