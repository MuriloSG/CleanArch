using CleanArch.Application.Clients.Commands;
using CleanArch.Application.Clients.Queries;
using CleanArch.Domain.Abstractions;
using CleanArch.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.Api.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ClientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateClient(CreateClientCommand command)
        {
            var createdClient = await _mediator.Send(command);
            return CreatedAtAction(nameof(CreateClient), new { id = createdClient.Id }, createdClient);
        }

        [HttpPut("activate/{Id}")]
        public async Task<IActionResult> ActivateClient(Guid Id)
        {
            var command = new ActivateClientCommand { ClientId = Id };
            var activatedClient = await _mediator.Send(command);
            return activatedClient != null ? Ok(activatedClient) : NotFound();
        }

        [HttpPut("deactivate/{Id}")]
        public async Task<IActionResult> DeactivateClient(Guid Id)
        {
            var command = new DeactivateClientCommand { ClientId = Id };
            var deactivatedClient = await _mediator.Send(command);
            return deactivatedClient != null ? Ok(deactivatedClient) : NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClients()
        {
            var query = new GetClientQuery();
            var clients = await _mediator.Send(query);
            return Ok(clients);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetClientById(Guid Id)
        {
            var query = new GetClientByIdQuery { ClientId = Id };
            var client = await _mediator.Send(query);
            return client != null ? Ok(client) : NotFound("Client not found");
        }
    }
}
