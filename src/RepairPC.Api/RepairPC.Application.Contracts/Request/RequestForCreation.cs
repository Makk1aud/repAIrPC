using RepairPC.Application.Contracts.Setup;

namespace RepairPC.Application.Contracts.Request;

public class RequestForCreation
{
    public DateTime CreationDate = DateTime.UtcNow;
    
    public required string QuestionBody {get;init;}
    
    public string? AnswerBody { get; init; }
    
    public required Guid SetupId { get; init; }
}