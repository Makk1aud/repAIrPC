using MediatR;
using RepairPC.Application.Contracts.Setup;

namespace RepairPC.Application.UseCases.Setup.GetListOfSetups;

public class GetListOfSetupsQuery : IRequest<IReadOnlyCollection<SetupForResponse>>
{
    
}