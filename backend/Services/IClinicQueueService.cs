using QueingService.DTOs;

namespace QueingService.Services;

public interface IClinicQueueService
{
    Task<ClinicQueuePatientDTO> AddPatientToQueue(ClinicQueueDTO model);
    Task<object> GetQueueRequestStatus(int queueId);
}
