using SpacecraftMaintenanceStation.Domain.Entities;

namespace SpacecraftMaintenanceStation.Application.MaintenanceRequests.DTO
{
    public sealed record MaintenanceRequestDTO(
            int BayId,
            int Id,
            string? SpaceCraftRegistrationNumber,
            string CustomerName,
            string ContactPhone,
            DateTimeOffset StartTime,
            DateTimeOffset EndTime,
            string ProblemDescription,
            string WorkDescription,
            MaintenanceStatus Status);
}
