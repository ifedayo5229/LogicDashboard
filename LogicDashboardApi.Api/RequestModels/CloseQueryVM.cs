namespace LogicDashboardApi.API.RequestModels
{
    public class CloseQueryVM:Model
    {
        public long Id { get; set; }
        public string QueryClosureNotes { get; set; }
        public string Recomendation { get; set; }
    }
}
