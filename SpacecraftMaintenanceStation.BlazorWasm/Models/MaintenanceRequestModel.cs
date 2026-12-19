namespace SpacecraftMaintenanceStation.BlazorWasm.Models
{    
    public sealed record MaintenanceRequestModel(
            int BayId,
            int Id,
            string? SpaceCraftRegistrationNumber,
            string CustomerName,
            string ContactPhone,
            DateTimeOffset StartTime,
            DateTimeOffset EndTime,
            string ProblemDescription,
            string WorkDescription,
            MaintenanceStatus Status)
    {
        public DateTime LocalStartTime => StartTime.LocalDateTime;
        public DateTime LocalEndTime => EndTime.LocalDateTime;
        public string CalendarText => string.IsNullOrWhiteSpace(ContactPhone) ? CustomerName : $"{CustomerName} · {ContactPhone} · {Status}";
    }
}
