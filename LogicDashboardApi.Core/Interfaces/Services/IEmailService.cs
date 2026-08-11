using LogicDashboardApi.Core.Dtos;
using LogicDashboardApi.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Interfaces.Services
{
    public interface IEmailService
    {
        Task<bool> Send(EmailRequestModel model);
   
    }
}
