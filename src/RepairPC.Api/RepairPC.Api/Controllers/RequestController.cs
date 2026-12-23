using MediatR;
using Microsoft.AspNetCore.Mvc;
using RepairPC.Application.Contracts.Request;
using RepairPC.Application.UseCases.Request.AddRequestCommand;
using RepairPC.Application.UseCases.Request.DeleteRequestCommand;
using RepairPC.Application.UseCases.Request.GetListOfRequests;
using RepairPC.Application.UseCases.Request.GetRequestByIdQuery;
using RepairPC.Application.UseCases.Request.UpdateRequestCommand;

namespace RepairPC.Api.Controllers;


[ApiController]
[Route("api/v1/[controller]")]
public class RequestController : ControllerBase
{
    private readonly ISender _sender;

    public RequestController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetListOfRequests(CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetListOfRequestsQuery(), cancellationToken));
    }

    [HttpGet("{requestId}")]
    public async Task<IActionResult> GetRequestById([FromRoute] Guid requestId, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetRequestByIdQuery() { ReqeustId = requestId }, cancellationToken));
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> AddRequest(
        [FromForm] RequestForCreation requestForCreation,
        [FromForm] IFormFileCollection? files,
        CancellationToken cancellationToken)
    {
        if (ValidateFiles(files))
            throw new Exception("Files count could be <= 3");
        
        var createdRequest = await _sender.Send(new AddRequestCommand()
        {
            RequestForCreation =  requestForCreation,
            Files = files 
        }, cancellationToken);
        return CreatedAtAction(nameof(GetRequestById), new {requestId = createdRequest.RequestId}, createdRequest);
    }

    [HttpPut("{requestId}")]
    public async Task<IActionResult> UpdateRequest(
        [FromRoute] Guid requestId,
        [FromBody] RequestForUpdate requestForUpdate,
        CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(
            new UpdateRequestCommand(){ReqeustId = requestId, RequestForUpdate = requestForUpdate},
            cancellationToken));
    }

    [HttpDelete("{requestId}")]
    public async Task<IActionResult> DeleteRequest([FromRoute] Guid requestId, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteRequestCommand() { ReqeustId = requestId }, cancellationToken);
        return NoContent();
    }

    private static bool ValidateFiles(IReadOnlyCollection<IFormFile>? files) =>
        files?.Count > 3; //&& files.All(x => x.ContentType.Equals());
}