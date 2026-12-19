using SpacecraftMaintenanceStation.Application.Abstractions.Messaging;
using SpacecraftMaintenanceStation.Application.Abstractions.Persistence;
using SpacecraftMaintenanceStation.Application.Common.Models;
using SpacecraftMaintenanceStation.Application.MaintenanceRequests.Add;
using SpacecraftMaintenanceStation.Domain.Entities;

namespace SpacecraftMaintenanceStation.Application.MaintenanceRequests.Update
{
    internal class UpdateCommandHandler : ICommandHandler<UpdateCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdateCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

        }
        public async Task<Result> Handle(UpdateCommand command, CancellationToken cancellationToken)
        {

            if (command.StartTime >= command.EndTime)
                return Result.Failure(new Error(ErrorCode.Validation, $"Incorrect time interval. EndTime({command.EndTime}) must be greater then  StartTime({command.StartTime})"));

            var nowTime = DateTimeOffset.Now;
            if (command.StartTime < nowTime || command.EndTime < nowTime)
                return Result.Failure(new Error(ErrorCode.Validation, $"Incorrect time interval. StartTime and EndTime must be greater then {nowTime}"));

            if (command.StartTime >= nowTime.AddDays(7) || command.EndTime >= nowTime.AddDays(7))
                return Result.Failure(new Error(ErrorCode.Validation, $"Incorrect time interval. StartTime  and EndTime must be less then {nowTime.AddDays(7)}"));

            var overlappingRequests = await _unitOfWork.MaintenanceRequests.GetByBayIdAsync(command.BayId, command.StartTime, command.EndTime, cancellationToken);
            //если в базе пока не появляются заявки со статусом Cancelled, достаточно такой проверки. в будущем нужно учитывать такие отмененные заявки!


            if (overlappingRequests.Any(x => x.Id != command.Id)) {
                return Result.Failure(new Error(ErrorCode.Conflict, $"The maintenance bay is already booked for part of the requested interval [{command.StartTime:O}, {command.EndTime:O})."));
            }

            var bay = await _unitOfWork.Bays.GetById(command.BayId, cancellationToken);

            if (bay == null) {
                return Result.Failure(new Error(ErrorCode.NotFound, $"Not found bay with bayId = {command.BayId}"));
            }

            var request = await _unitOfWork.MaintenanceRequests.GetByIdAsync(command.Id, cancellationToken);

            if (request == null) {
                return Result.Failure(new Error(ErrorCode.NotFound, $"Not found request with Id = {command.Id}"));
            }

            request.ChangeBay(bay);
            request.ChangeSpaceCraftRegistrationNumber(command.SpaceCraftRegistrationNumber);
            request.ChangeCustomerName(command.CustomerName);
            request.ChangeContactPhone(command.ContactPhone);
            request.ChangeTime(command.StartTime, command.EndTime);
            request.ChangeProblemDescription(command.ProblemDescription);
          //TODO  request.ChangeWorkDescription(command.WorkDescription);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
