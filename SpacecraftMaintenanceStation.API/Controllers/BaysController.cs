using Microsoft.AspNetCore.Mvc;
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

            using (_logger.BeginScope(new Dictionary<string, object>{ ["Operation"] = "GetAll" })) {
                // Выполнение операции
                var result = await _getAllQueryHandler.Handle(new GetAllQuery(), cancellationToken);

                if (result.IsFailure) {
                    return this.ToActionResult(result.Error!);
                }

                _logger.LogInformation("Retrieved {BayCount} maintenance bays", result.Data!.Count);
                _logger.LogDebug("Testing category override");
                return Ok(result.Data);
            }

        }

    }
}
