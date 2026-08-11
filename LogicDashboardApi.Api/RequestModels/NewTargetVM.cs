namespace LogicDashboardApi.API.RequestModels
{
    public class NewTargetVM:Model
    {
        public long AppointmentConfirmationId { get; set; }
        public string Target { get; set; }
    }
}
