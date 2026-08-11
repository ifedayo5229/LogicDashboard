namespace LogicDashboardApi.API.RequestModels
{
    public class InitiatorDocVm
    {
        public long QueryId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentContent { get; set; }
        public string DocumentPath { get; set; }
        public string ContentType { get; set; }
        public string DocumentDescription { get; set; }
    }
}
