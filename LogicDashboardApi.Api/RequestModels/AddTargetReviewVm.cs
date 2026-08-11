namespace LogicDashboardApi.API.RequestModels
{
    public class AddTargetReviewVm:Model
    {
        public long ProbationTargetAndGoalId { get; set; }
        public string LevelAcheived { get; set; }
        public string ObjectiveOutcome { get; set; }

        public string FactorThatAided { get; set; }

       
    }
}
