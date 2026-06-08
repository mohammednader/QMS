using QueingService.DTOs;
using QueingService.Models;
using QueingService.Models.Shared;

namespace QueingService.Services;

public interface IQueueService
{
    // Queue CRUD
    Task<BaseResponse> AddUpdateQueue(string userName, QueueDTO model);
    Task<BaseResponse> DeleteQueue(int queueId);
    Task<BaseResponse> ToggleQueueActive(int queueId);

    // Sub-entities
    Task<BaseResponse> AddUpdateQueueStatus(string userName, DTOs.QueueStatus model);
    Task<BaseResponse> DeleteQueueStatus(int id);
    Task<BaseResponse> AddUpdateQueueRequestType(string userName, DTOs.QueueRequestType model);
    Task<BaseResponse> DeleteQueueRequestType(int id);
    Task<BaseResponse> AddUpdateQueueWindow(string userName, QueueWindowDTO model);
    Task<BaseResponse> DeleteQueueWindow(int id);
    Task<BaseResponse> AssignEmployeeToWindow(string userName, int windowId);

    // Patients
    Task<BaseResponse> AddPatientToQueue(string userName, QueuePatientDTO model);
    Task<BaseResponse> UpdatePatient(string userName, QueuePatientDTO model);
    Task<BaseResponse> RemovePatientFromQueue(string userName, long patientId);
    Task<BaseResponse> UpdatePatientQueueStatus(string userName, long patientQueueId);
    Task<BaseResponse> CallPatientInQueue(string userName, long patientQueueId);
    Task<bool> IsDuplicatePatient(string nationalId, int queueId);

    // Queries
    Task<List<QueueDTO>> GetQueues();
    Task<QueueDetailsResponse> GetQueueDetails(int queueId, List<string>? clinicIds = null, bool? isReception = null);
    Task<PatientsInQueueResponse> GetTodayPatientsInQueue(int queueId, List<string>? clinicIds = null, List<string>? departmentIds = null);
    Task<List<DTOs.QueueStatus>> GetQueueStatusList(int queueId);
    Task<List<DTOs.QueueRequestType>> GetQueueRequestTypes(int queueId);
    Task<QueuePatientDTO?> GetPatientInQueue(long patientId);
    Task<List<QueuePatientLog>> GetPatientLogs(int queueId);
}
