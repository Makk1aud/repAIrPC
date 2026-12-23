namespace RepairPC.Application.Contracts.Request;

public class RequestForUpdate
{
    public string QuestionBody {get;init;}
    
    public Guid SetupId { get; init; }
}
