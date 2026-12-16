using MediatR;
using Microsoft.AspNetCore.Mvc;
using RepairPC.Application.UseCases.Setup.GetSetupById;

namespace RepairPC.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SetupController : ControllerBase
{
    private readonly ISender _sender;

    public SetupController(ISender sender)
    {
        _sender = sender;
    }
    
    [HttpGet("{setupId}")]
    public async Task<IActionResult> GetSetupById([FromRoute] Guid setupId, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetSetupByIdQuery() { SetupId = setupId }, cancellationToken));
    }
}