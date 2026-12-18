using MediatR;
using Microsoft.AspNetCore.Mvc;
using RepairPC.Application.Contracts.Setup;
using RepairPC.Application.UseCases.Setup.AddSetup;
using RepairPC.Application.UseCases.Setup.DeleteSetup;
using RepairPC.Application.UseCases.Setup.GetListOfSetups;
using RepairPC.Application.UseCases.Setup.GetSetupById;
using RepairPC.Application.UseCases.Setup.UpdateSetup;

namespace RepairPC.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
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

    [HttpGet]
    public async Task<IActionResult> GetSetups(CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetListOfSetupsQuery(), cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> AddSetup([FromBody] SetupForManipulation setupForManipulation, CancellationToken cancellationToken)
    {
        var createdSetup = await _sender.Send(new AddSetupCommand() { SetupForManipulation = setupForManipulation }, cancellationToken);
        return CreatedAtAction(nameof(GetSetupById), new { setupId = createdSetup.SetupId }, createdSetup);
    }

    [HttpPut("{setupId}")]
    public async Task<IActionResult> UpdateSetup(
        [FromRoute] Guid setupId,
        [FromBody] SetupForManipulation setupForManipulation,
        CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new UpdateSetupCommand(){SetupForManipulation = setupForManipulation, SetupId = setupId}, cancellationToken));
    }

    [HttpDelete("{setupId}")]
    public async Task<IActionResult> DeleteSetup([FromRoute] Guid setupId, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteSetupCommand(){SetupId = setupId}, cancellationToken);
        return NoContent();
    }
}