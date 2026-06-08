namespace QueingService.Models;

public class Queue
{
    public int id { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public string? Description { get; set; }
    public string? Department { get; set; }
    public string? userId { get; set; }
    public int orgId { get; set; }
    public bool isActive { get; set; } = true;
    public string? Link { get; set; }

    public ICollection<QueueWindow> Windows { get; set; } = [];
    public ICollection<QueueStatus> Statuses { get; set; } = [];
    public ICollection<QueueRequestType> RequestTypes { get; set; } = [];
}

public class QueueWindow
{
    public int id { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public string? AssignedEmployee { get; set; }
    public int orgId { get; set; }
    public bool isActive { get; set; } = true;
    public long? QueuePatientId { get; set; }
    public string? ClinicId { get; set; }
    public bool IsReception { get; set; }
    public int? DepartmentId { get; set; }
    public int QueueId { get; set; }

    public Queue? Queue { get; set; }
}

public class QueuePatient
{
    public long Id { get; set; }
    public string? MRN { get; set; }
    public string? NationalId { get; set; }
    public string? RandomId { get; set; }
    public string? ClinicId { get; set; }
    public int? DepartmentId { get; set; }
    public DateTime ArrivalTime { get; set; } = DateTime.Now;
    public int QueueId { get; set; }
    public int QueueStatusId { get; set; }
    public int QueueRequestTypeId { get; set; }
    public DateTime LatestUpdate { get; set; } = DateTime.Now;

    public Queue? Queue { get; set; }
}

public class QueueStatus
{
    public int id { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public int sorting { get; set; }
    public bool isActive { get; set; } = true;
    public int QueueId { get; set; }

    public Queue? Queue { get; set; }
}

public class QueueRequestType
{
    public int id { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public bool isActive { get; set; } = true;
    public int QueueId { get; set; }

    public Queue? Queue { get; set; }
}

public class QueuePatientLog
{
    public long Id { get; set; }
    public string? Action { get; set; }
    public DateTime ActionTime { get; set; } = DateTime.Now;
    public int QueueId { get; set; }
    public long QueuePatientId { get; set; }
    public string? RandomId { get; set; }
    public string? ActionUser { get; set; }
}
