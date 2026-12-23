using System.ComponentModel.DataAnnotations;

namespace RepairPC.Application.Contracts.Request;

public class RequestForCreation
{
    [MaxLength(1000)]
    public required string QuestionBody { get; init; }
    
    public required Guid SetupId { get; init; }
}
