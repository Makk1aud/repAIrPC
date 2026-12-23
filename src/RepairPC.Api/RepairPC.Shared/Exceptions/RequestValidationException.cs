namespace RepairPC.Shared.Exceptions;

public sealed class RequestValidationException(string message) : Exception(message);
