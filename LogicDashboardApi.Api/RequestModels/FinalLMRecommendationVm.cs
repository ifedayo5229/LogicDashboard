namespace LogicDashboardApi.API.RequestModels
{
    public class FinalLMRecommendationVm:Model
    {
        public long Id { get; set; }
        public string LineManagerComment { get; set; }
        public string EmployeeStrength { get; set; }
        public string EmployeeDevelopmentNeeds { get; set; }
        public string FocusForTheNextPeriod { get; set; }
        public string AppraisalConclusion { get; set; }
    }
}
