namespace SpacecraftMaintenanceStation.BlazorWasm.Models
{
    public class EditMaintenanceRequestModel
    {
        public int BayId { get; set; }
        public int Id  { get; set; }
        public string? SpaceCraftRegistrationNumber { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public DateTime LocalStartTime { get; set; }
        public DateTime LocalEndTime { get; set; }
        public string ProblemDescription { get; set; } = string.Empty;
    }
}
