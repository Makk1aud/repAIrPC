namespace RepairPC.Application.Contracts.Request;

public class RequestForCreation
{
    public required string QuestionBody { get; init; }
    
    public required Guid SetupId { get; init; }
}
