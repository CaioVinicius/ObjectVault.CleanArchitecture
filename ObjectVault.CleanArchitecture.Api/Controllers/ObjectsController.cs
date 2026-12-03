using ObjectVault.CleanArchitecture.Api.Models;
using ObjectVault.CleanArchitecture.Application.UseCases.CreateObject.Dtos;
using ObjectVault.CleanArchitecture.Application.UseCases.RemoveObject.Dtos;
using ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos;
using ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ObjectVault.CleanArchitecture.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ObjectsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ObjectsController> _logger;

        public ObjectsController(ILogger<ObjectsController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] SearchObjectRequest command, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _mediator.Send(command, cancellationToken);
                return response.ToActionResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while searching for objects.");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateObjectRequest command, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _mediator.Send(command, cancellationToken);
                return response.ToActionResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating object");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute]string id,[FromBody] UpdateObjectRequest command, CancellationToken cancellationToken)
        {
            try
            {
                command.Id = id;
                var response = await _mediator.Send(command, cancellationToken);
                return response.ToActionResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating object");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _mediator.Send(new RemoveObjectRequest(id), cancellationToken);
                return response.ToActionResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting object with id {Id}.", id);
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
