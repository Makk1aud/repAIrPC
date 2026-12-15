namespace RepairPC.Domain.Entity;

public class Request
{
    public Guid RequestId { get; set; }
    
    public DateTime CreationDate { get; set; }
    
    public required string QuestionBody {get;set;}
    
    public string? AnswerBody { get; set; }
    
    public Guid SetupId {get;set;}
    
    public virtual Setup Setup {get;set;}
}