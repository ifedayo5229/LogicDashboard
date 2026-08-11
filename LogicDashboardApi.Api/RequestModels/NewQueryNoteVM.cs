namespace LogicDashboardApi.API.RequestModels
{
    public class NewQueryNoteVM:Model
    {
        public long QueryId { get; set; }
        public string Notes { get; set; }
        public string Creator { get; set; }
    }
}
