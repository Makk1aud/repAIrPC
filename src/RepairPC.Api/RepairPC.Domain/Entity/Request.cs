using RepairPC.Shared.Exceptions;

namespace RepairPC.Domain.Entity;

public class Request
{
    public Guid RequestId { get; set; }
    
    public DateTime CreationDate { get; set; }
    
    public required string QuestionBody {get;set;}
    
    public RequestStatus Status { get; private set; } = RequestStatus.Pending;

    public string? AnswerBody { get; private set; }

    public DateTime? AnswerDate { get; private set; }
    
    public Guid SetupId {get;set;}
    
    public virtual Setup Setup {get;set;}

    public void StartProcessing()
    {
        if (Status is not (RequestStatus.Pending or RequestStatus.Failed))
            throw new ConflictException("Only pending or failed requests can be processed.");

        Status = RequestStatus.Processing;
    }

    public void MarkFailed()
    {
        if (Status != RequestStatus.Processing)
            throw new ConflictException("Only a request being processed can fail.");

        Status = RequestStatus.Failed;
    }

    internal void SetAnswer(string answer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(answer);
        if (Status != RequestStatus.Processing)
            throw new ConflictException("Only a request being processed can be answered.");

        AnswerBody = answer;
        AnswerDate = DateTime.UtcNow;
        Status = RequestStatus.Completed;
    }
}
