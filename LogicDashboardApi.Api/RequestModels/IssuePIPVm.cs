using System.ComponentModel.DataAnnotations;

namespace LogicDashboardApi.API.RequestModels
{
    public class IssuePIPVm
    {
        public long Id { get; set; }
      
        public string Comment { get; set; }
        public bool EmployeeHasComputer { get; set; }
    }
}
