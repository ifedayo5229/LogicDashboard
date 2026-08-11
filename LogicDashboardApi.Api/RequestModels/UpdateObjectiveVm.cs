namespace LogicDashboardApi.API.RequestModels
{
    public class UpdateObjectiveVm
    {
        public long Id { get; set; }
        public string FocusArea { get; set; }
        public string DevelopmentAction { get; set; }
        public string PerformanceExpectation { get; set; }
        public string Metrics { get; set; }
        public string Timeline { get; set; }
    }
}
