using QueingService.Models;
using QueingService.Models.Shared;

namespace QueingService.DTOs;

public class QueueDTO
{
    public int id { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public string? Description { get; set; }
    public string? Department { get; set; }
    public string? Link { get; set; }
    public string? userId { get; set; }
    public int orgId { get; set; }
    public bool isActive { get; set; }

    public static QueueDTO FromEntity(Queue e) => new()
    {
        id = e.id, Name = e.Name, NameAr = e.NameAr, Description = e.Description,
        Department = e.Department, Link = e.Link, userId = e.userId,
        orgId = e.orgId, isActive = e.isActive
    };
}

public class QueueWindowDTO
{
    public int id { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public string? AssignedEmployee { get; set; }
    public int orgId { get; set; }
    public bool isActive { get; set; }
    public long? QueuePatientId { get; set; }
    public string? RandomId { get; set; }
    public string? ClinicId { get; set; }
    public bool IsReception { get; set; }
    public int? DepartmentId { get; set; }
    public int QueueId { get; set; }

    public static QueueWindowDTO FromEntity(QueueWindow e) => new()
    {
        id = e.id, Name = e.Name, NameAr = e.NameAr, AssignedEmployee = e.AssignedEmployee,
        orgId = e.orgId, isActive = e.isActive, QueuePatientId = e.QueuePatientId,
        ClinicId = e.ClinicId, IsReception = e.IsReception, DepartmentId = e.DepartmentId, QueueId = e.QueueId
    };
}

public class QueuePatientDTO
{
    public long Id { get; set; }
    public string? MRN { get; set; }
    public string? NationalId { get; set; }
    public string? RandomId { get; set; }
    public DateTime ArrivalTime { get; set; }
    public int QueueId { get; set; }
    public int QueueStatusId { get; set; }
    public string? QueueStatusName { get; set; }
    public int QueueRequestTypeId { get; set; }
    public string? QueueRequestTypeName { get; set; }
    public string? AssignedWindow { get; set; }
    public DateTime LatestUpdate { get; set; }
    public string? ClinicId { get; set; }
    public int? DepartmentId { get; set; }

    public static QueuePatientDTO FromEntity(QueuePatient e) => new()
    {
        Id = e.Id, MRN = e.MRN, NationalId = e.NationalId, RandomId = e.RandomId,
        ArrivalTime = e.ArrivalTime, QueueId = e.QueueId, QueueStatusId = e.QueueStatusId,
        QueueRequestTypeId = e.QueueRequestTypeId, LatestUpdate = e.LatestUpdate,
        ClinicId = e.ClinicId, DepartmentId = e.DepartmentId
    };
}

public class QueueDetailsResponse : BaseResponse
{
    public QueueDTO? Queue { get; set; }
    public List<QueueWindowDTO> Windows { get; set; } = [];
    public List<QueueStatus> Statuses { get; set; } = [];
    public List<QueueRequestType> RequestTypes { get; set; } = [];
}

public class PatientsInQueueResponse : BaseResponse
{
    public List<QueuePatientDTO> QueuePatients { get; set; } = [];
}

public class QueueStatus
{
    public int id { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public int sorting { get; set; }
    public bool isActive { get; set; }
    public int QueueId { get; set; }
}

public class QueueRequestType
{
    public int id { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public bool isActive { get; set; }
    public int QueueId { get; set; }
}

// Used for ClinicQueue integration with RCHapi BestCare
public class ClinicQueueDTO
{
    public string? nationalId { get; set; }
    public int queueId { get; set; }
    public int? orgId { get; set; }
}

// Flattened — does NOT inherit BaseResponse to avoid Id/id camelCase collision
public class ClinicQueuePatientDTO
{
    public bool IsValid { get; set; }
    public string? Message { get; set; }
    public string? ArMessage { get; set; }
    public long PatientQueueId { get; set; }   // renamed to avoid any shadow
    public int QueueId { get; set; }
    public string? MRN { get; set; }
    public string? RandomId { get; set; }
    public string? QueueStatusName { get; set; }
    public DateTime ArrivalTime { get; set; }
    public string? ClinicId { get; set; }
    public string? ClinicNameAr { get; set; }
    public string? ClinicNameEn { get; set; }
    public string? DoctorNameAr { get; set; }
}
