using System;
using System.ComponentModel.DataAnnotations;

namespace LogicDashboardApi.API.RequestModels
{
    public class InitiatePIPVM
    {
        [Required(ErrorMessage = "Message is required")]
        public string HRBPName { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string HRBPEMail { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string HRBPComment { get; set; }
        public string LinemanagerEmail { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string LineManagerName { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string EmployeeName { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string EmployeeEmail { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string EmployeeDesignation { get; set; }

        public string EmployeeDepartment { get; set; }
        public long EmployeeDepartmentId { get; set; }


        public bool IsPlantManagerToApprove { get; set; }
        public string PlantManagerEmail { get; set; }
        public string PlantManagerName { get; set; }
        public string PlantHREmail { get; set; }
        public string PlantHRName { get; set; }


        public string FunctionalDirectorEmail { get; set; }
        public string FunctionalDirectorName { get; set; }
        public string Location {  get; set; }
 
    }
}
