using MediatR;
using RepairPC.Application.Contracts.Request;

namespace RepairPC.Application.UseCases.Request.GetListOfRequests;

public class GetListOfRequestsQuery : IRequest<IReadOnlyCollection<RequestForResponse>>, IRequest
{ }