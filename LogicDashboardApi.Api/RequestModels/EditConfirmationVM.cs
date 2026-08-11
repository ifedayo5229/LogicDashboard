using System;

namespace LogicDashboardApi.API.RequestModels
{
    public class EditConfirmationVM : Model
    {
        public long Id { get; set; }
        //public long FunctionId { get; set; }
        public string EmployeeBand { get; set; }
        public long UnitId { get; set; }
        public string UnitName { get; set; }
        public DateTime? DateAppointed { get; set; }
        public int NumberFMonthsOnDeck { get; set; }
        public DateTime? DueDate { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeeNumber { get; set; }
        public string EmployeeDesignation { get; set; }

        public int EmployeeDepartmentId { get; set; }
        public string EmployeeDepartment { get; set; }

        public string EmployeeLocation { get; set; }
        //public int EmployeeLocationId { get; set; }


        //public string InitiatorName { get; set; }
        public string LineManagerToApprove { get; set; }
        public string LineManagerPosition { get; set; }

        public string HeadOfDepartmentToApprove { get; set; }
        public string HeadOfDepartmentToApprovePosition { get; set; }
        public string LineManagerRecommendation { get; set; }

        public string HRBPToApprove { get; set; }
        public string HRBPPosition { get; set; }
        public bool IsPlantManagerToApprove { get; set; }
        public string PlantManagerToApprove { get; set; }
        public string PlantManagerPosition { get; set; }

        public string FunctionalDirectorToApprove { get; set; }
        public string FunctionalDirectorPosition { get; set; }

        public string OHRDToApprove { get; set; }
        public string OHRDPosition { get; set; }


        public bool IsCCEOToApprove { get; set; }
        public string CCEOToApprove { get; set; }
        public string CCEOPosition { get; set; }
    }
}
