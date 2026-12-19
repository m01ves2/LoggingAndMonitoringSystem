using SpacecraftMaintenanceStation.Application.Abstractions.Messaging;
using SpacecraftMaintenanceStation.Application.Common.Models;

namespace SpacecraftMaintenanceStation.Application.MaintenanceRequests.Update
{
    public sealed record UpdateCommand(
        int BayId,
        int Id,
        string? SpaceCraftRegistrationNumber,
        string CustomerName,
        string ContactPhone,
        DateTimeOffset StartTime,
        DateTimeOffset EndTime,
        string ProblemDescription,
        string WorkDescription) : ICommand<Result>;
}
