namespace SpacecraftMaintenanceStation.BlazorWasm.Models
{
    public class AddMaintenanceRequestModel
    {
        public int BayId { get; set; }
        public string? SpaceCraftRegistrationNumber {  get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public DateTime LocalStartTime { get; set; }
        public DateTime LocalEndTime { get; set; }
        public string ProblemDescription { get; set; } = string.Empty;
    }
}