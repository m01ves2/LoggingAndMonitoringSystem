using Microsoft.AspNetCore.Mvc;
using SpacecraftMaintenanceStation.API.Mappers;
using SpacecraftMaintenanceStation.Application.Abstractions.Messaging;
using SpacecraftMaintenanceStation.Application.Bays.DTO;
using SpacecraftMaintenanceStation.Application.Bays.GetAll;
using SpacecraftMaintenanceStation.Application.Common.Models;
using SpacecraftMaintenanceStation.Domain.Entities;

namespace SpacecraftMaintenanceStation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaysController : ControllerBase
    {
        private readonly IQueryHandler<GetAllQuery, Result<IReadOnlyList<BayDTO>>> _getAllQueryHandler;
        private readonly ILogger<BaysController> _logger;

        public BaysController(IQueryHandler<GetAllQuery, Result<IReadOnlyList<BayDTO>>> getAllQueryHandler,
                              ILogger<BaysController> logger)
        {
            _getAllQueryHandler = getAllQueryHandler;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _getAllQueryHandler.Handle(new GetAllQuery(), cancellationToken);

            if (result.IsFailure) {
                return this.ToActionResult(result.Error!);
            }

            _logger.LogInformation($"Retrieved {result.Data!.Count} maintenance bays (string interpolation)");
            _logger.LogInformation("Retrieved {BayCount} maintenance bays", result.Data!.Count);

            //_logger.LogTrace("Trace message");
            //_logger.LogDebug("Debug message");
            //_logger.LogInformation("Information message");
            //_logger.LogWarning("Warning message");
            //_logger.LogError("Error message");
            //_logger.LogCritical("Critical message");

            return Ok(result.Data);
        }

    }
}
