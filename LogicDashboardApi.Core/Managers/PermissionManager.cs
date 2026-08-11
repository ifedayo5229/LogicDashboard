using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.DTOs;
using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Managers
{
    public class PermissionManager : IPermissionManager
    {
        private readonly IPermissionRepository permissionRepository;
        public PermissionManager(IPermissionRepository permissionRepository)
        {
            this.permissionRepository = permissionRepository;
        }

        public async Task<PermissionDto[]> GetPermissions()
        {
            return await permissionRepository.GetPermissions();
        }
    }
}
