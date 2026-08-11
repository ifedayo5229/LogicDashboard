using LogicDashboardApi.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
using LogicDashboardApi.Core.Exceptions;

namespace LogicDashboardApi.Core.Interfaces.Services
{
    public interface ILoggerService<T>
    {
        void LogInformation(string msg);
        void LogError(Exception ex);
        void LogDebug(Exception ex);
        void LogWarning(Exception ex);
    }
}