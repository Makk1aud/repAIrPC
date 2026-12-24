using RepairPC.Application.Contracts.Request;
using RepairPC.Application.Contracts.Setup;
using RepairPC.Domain.Entity;

namespace RepairPC.Application.Mapper;

public static class DomainToDtoMappers
{
    extension(Setup setup)
    {
        public SetupForResponse ToSetupResponse() =>
            new SetupForResponse(setup.SetupId, setup.GpuName, setup.CpuName);
    }

    extension(SetupForManipulation setupForManipulation)
    {
        public Setup ToSetup() =>
            new Setup()
            {
                GpuName = setupForManipulation.GpuName,
                CpuName = setupForManipulation.CpuName
            };

        public Setup ToSetup(Setup updatingSetup)
        {
            updatingSetup.GpuName = setupForManipulation.GpuName;
            updatingSetup.CpuName = setupForManipulation.CpuName;
            return updatingSetup;
        }
    }


    public static RequestForResponse ToRequestResponse(this Request request) =>
        new RequestForResponse()
        {
            RequestId = request.RequestId,
            CreationDate = request.CreationDate,
            Status = request.Status.ToString(),
            AnswerDate = request.AnswerDate,
            QuestionBody = request.QuestionBody,
            AnswerBody = request.AnswerBody,
            SetupResponse = request.Setup.ToSetupResponse()
        };

    public static Request ToRequest(this RequestForCreation requestForCreation) =>
        new Request
        {
            QuestionBody = requestForCreation.QuestionBody,
            CreationDate = DateTime.UtcNow,
            SetupId = requestForCreation.SetupId
        };

    public static Request ToRequest(this RequestForUpdate requestForUpdate, Request updatingRequest)
    {
        updatingRequest.QuestionBody = requestForUpdate.QuestionBody;
        updatingRequest.SetupId = requestForUpdate.SetupId;
        return updatingRequest;
    }
}
