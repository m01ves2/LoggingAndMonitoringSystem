using Microsoft.AspNetCore.Mvc;
using Serilog.Context;
using SpacecraftMaintenanceStation.API.Mappers;
using SpacecraftMaintenanceStation.Application.Abstractions.Messaging;
using SpacecraftMaintenanceStation.Application.Bays.DTO;
using SpacecraftMaintenanceStation.Application.Bays.GetAll;
using SpacecraftMaintenanceStation.Application.Common.Models;

namespace SpacecraftMaintenanceStation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaysController : ControllerBase
    {
        private readonly IQueryHandler<GetAllQuery, Result<IReadOnlyList<BayDTO>>> _getAllQueryHandler;
        private readonly ILogger<BaysController> _logger;

        public BaysController(IQueryHandler<GetAllQuery, Result<IReadOnlyList<BayDTO>>> getAllQueryHandler, ILogger<BaysController> logger)
        {
            _getAllQueryHandler = getAllQueryHandler;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            Result<IReadOnlyList<BayDTO>> result;
            using (LogContext.PushProperty("Operation", "GetAll")) { //GetAll будет добавляться настройку outputTemplate в поле {Operation} в Program.cs/(...).WriteTo.Console(outputTemplate:"{Operation}")
                //Теперь свойство Operation = "GetAll" будет автоматически добавляться не только к сообщениям контроллера,
                //но и к событиям логгирования, возникающим внутри всей цепочки вызовов
                //Но тут возникает проблема: не нарушили ли мы сейчас принцип независимости прикладного кода от конкретной реализации логгирования? теперь контроллер напрямую зависит от Serilog!!!
                //Именно эту проблему мы решим через стандартный ILogger.BeginScope()

                _logger.LogInformation("Retrieving bays");

                // Выполнение операции
                result = await _getAllQueryHandler.Handle(new GetAllQuery(), cancellationToken);

                if (result.IsFailure) {
                    return this.ToActionResult(result.Error!);
                }

                _logger.LogInformation("Retrieved {BayCount} maintenance bays", result.Data!.Count);

                _logger.LogInformation("Operation completed");
            }

            _logger.LogInformation("Outside operation");

            return Ok(result.Data);
        }

    }
}
