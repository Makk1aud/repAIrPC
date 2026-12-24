using System.ComponentModel.DataAnnotations;

namespace RepairPC.Application.Contracts.Request;

public class RequestForUpdate
{
    [MaxLength(1000)]
    public required string QuestionBody { get; init; }
    
    public Guid SetupId { get; init; }
}
