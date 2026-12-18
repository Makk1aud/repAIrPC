using RepairPC.Application.Contracts.Setup;

namespace RepairPC.Application.Contracts.Request;

public record RequestForResponse()
{
    public Guid RequestId { get; set; }
    
    public DateTime CreationDate { get; set; }
    
    public required string QuestionBody {get;set;}
    
    public string? AnswerBody { get; set; }
    
    public SetupForResponse? SetupResponse { get; set; }
}