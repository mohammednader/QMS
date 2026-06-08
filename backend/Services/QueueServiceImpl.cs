using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;
using QueingService.Data;
using QueingService.DTOs;
using QueingService.Models;
using QueingService.Models.Shared;

namespace QueingService.Services;

public class QueueServiceImpl : IQueueService
{
    private readonly QueueDbContext _db;
    private readonly ILogger<QueueServiceImpl> _logger;
    private readonly IConfiguration _config;

    public QueueServiceImpl(QueueDbContext db, ILogger<QueueServiceImpl> logger, IConfiguration config)
    {
        _db = db;
        _logger = logger;
        _config = config;
    }

    private static string GenerateRandomId() =>
        new Random().Next(1000, 9999).ToString();

    public async Task<BaseResponse> AddUpdateQueue(string userName, QueueDTO model)
    {
        var response = new BaseResponse();
        try
        {
            var existing = model.id > 0 ? await _db.Queues.FindAsync(model.id) : null;
            if (existing == null)
            {
                var q = new Models.Queue
                {
                    Name = model.Name, NameAr = model.NameAr, Description = model.Description,
                    Department = model.Department, userId = userName, orgId = model.orgId,
                    isActive = model.isActive, Link = model.Link
                };
                _db.Queues.Add(q);
                await _db.SaveChangesAsync();
                response.IsValid = true; response.Id = q.id;
                response.Message = "Queue added"; response.ArMessage = "تمت إضافة القائمة";
            }
            else
            {
                existing.Name = model.Name; existing.NameAr = model.NameAr;
                existing.Description = model.Description; existing.isActive = model.isActive;
                await _db.SaveChangesAsync();
                response.IsValid = true; response.Id = existing.id; response.Message = "Queue updated";
            }
        }
        catch (Exception ex) { _logger.LogError(ex, "AddUpdateQueue"); response.IsValid = false; response.Message = ex.Message; }
        return response;
    }

    public async Task<BaseResponse> DeleteQueue(int queueId)
    {
        var q = await _db.Queues.FindAsync(queueId);
        if (q == null) return new BaseResponse { IsValid = false, Message = "Queue not found" };
        q.isActive = false;
        await _db.SaveChangesAsync();
        return new BaseResponse { IsValid = true, Message = "Queue deactivated", ArMessage = "تم إلغاء تفعيل القائمة" };
    }

    public async Task<BaseResponse> ToggleQueueActive(int queueId)
    {
        var q = await _db.Queues.FindAsync(queueId);
        if (q == null) return new BaseResponse { IsValid = false, Message = "Queue not found" };
        q.isActive = !q.isActive;
        await _db.SaveChangesAsync();
        return new BaseResponse { IsValid = true, Message = q.isActive ? "Queue activated" : "Queue deactivated" };
    }

    public async Task<BaseResponse> DeleteQueueStatus(int id)
    {
        var s = await _db.QueueStatuses.FindAsync(id);
        if (s == null) return new BaseResponse { IsValid = false, Message = "Status not found" };
        s.isActive = false;
        await _db.SaveChangesAsync();
        return new BaseResponse { IsValid = true, Message = "Status removed" };
    }

    public async Task<BaseResponse> DeleteQueueRequestType(int id)
    {
        var r = await _db.QueueRequestTypes.FindAsync(id);
        if (r == null) return new BaseResponse { IsValid = false, Message = "Request type not found" };
        r.isActive = false;
        await _db.SaveChangesAsync();
        return new BaseResponse { IsValid = true, Message = "Request type removed" };
    }

    public async Task<BaseResponse> DeleteQueueWindow(int id)
    {
        var w = await _db.QueueWindows.FindAsync(id);
        if (w == null) return new BaseResponse { IsValid = false, Message = "Window not found" };
        w.isActive = false;
        await _db.SaveChangesAsync();
        return new BaseResponse { IsValid = true, Message = "Window removed" };
    }

    public async Task<BaseResponse> UpdatePatient(string userName, QueuePatientDTO model)
    {
        var p = await _db.QueuePatients.FindAsync(model.Id);
        if (p == null) return new BaseResponse { IsValid = false, Message = "Patient not found" };
        p.ClinicId     = model.ClinicId;
        p.DepartmentId = model.DepartmentId;
        p.QueueRequestTypeId = model.QueueRequestTypeId;
        p.LatestUpdate = DateTime.Now;
        await _db.SaveChangesAsync();
        _db.QueuePatientLogs.Add(new QueuePatientLog { Action = "Updated", QueueId = p.QueueId, QueuePatientId = p.Id, RandomId = p.RandomId, ActionUser = userName, ActionTime = DateTime.Now });
        await _db.SaveChangesAsync();
        return new BaseResponse { IsValid = true, Message = "Patient updated" };
    }

    public async Task<BaseResponse> RemovePatientFromQueue(string userName, long patientId)
    {
        var p = await _db.QueuePatients.FindAsync(patientId);
        if (p == null) return new BaseResponse { IsValid = false, Message = "Patient not found" };
        var lastStatus = await _db.QueueStatuses.Where(s => s.QueueId == p.QueueId && s.isActive)
            .OrderByDescending(s => s.sorting).FirstOrDefaultAsync();
        if (lastStatus != null)
        {
            p.QueueStatusId = lastStatus.id;
            p.LatestUpdate  = DateTime.Now;
        }
        _db.QueuePatientLogs.Add(new QueuePatientLog { Action = "Removed", QueueId = p.QueueId, QueuePatientId = p.Id, RandomId = p.RandomId, ActionUser = userName, ActionTime = DateTime.Now });
        await _db.SaveChangesAsync();
        return new BaseResponse { IsValid = true, Message = "Patient removed from active queue" };
    }

    public async Task<bool> IsDuplicatePatient(string nationalId, int queueId)
    {
        var today = DateTime.Today;
        var lastStatus = await _db.QueueStatuses.Where(s => s.QueueId == queueId && s.isActive)
            .OrderByDescending(s => s.sorting).Select(s => s.id).FirstOrDefaultAsync();
        return await _db.QueuePatients.AnyAsync(p =>
            p.NationalId == nationalId && p.QueueId == queueId &&
            p.QueueStatusId != lastStatus &&
            p.ArrivalTime >= today);
    }

    public async Task<BaseResponse> AddUpdateQueueStatus(string userName, DTOs.QueueStatus model)
    {
        var response = new BaseResponse();
        try
        {
            var existing = model.id > 0 ? await _db.QueueStatuses.FindAsync(model.id) : null;
            if (existing == null)
            {
                var s = new Models.QueueStatus { Name = model.Name, NameAr = model.NameAr, sorting = model.sorting, isActive = model.isActive, QueueId = model.QueueId };
                _db.QueueStatuses.Add(s);
                await _db.SaveChangesAsync();
                response.IsValid = true; response.Id = s.id;
            }
            else { existing.Name = model.Name; existing.NameAr = model.NameAr; existing.sorting = model.sorting; await _db.SaveChangesAsync(); response.IsValid = true; response.Id = existing.id; }
        }
        catch (Exception ex) { response.IsValid = false; response.Message = ex.Message; }
        return response;
    }

    public async Task<BaseResponse> AddUpdateQueueRequestType(string userName, DTOs.QueueRequestType model)
    {
        var response = new BaseResponse();
        try
        {
            var existing = model.id > 0 ? await _db.QueueRequestTypes.FindAsync(model.id) : null;
            if (existing == null)
            {
                var rt = new Models.QueueRequestType { Name = model.Name, NameAr = model.NameAr, isActive = model.isActive, QueueId = model.QueueId };
                _db.QueueRequestTypes.Add(rt);
                await _db.SaveChangesAsync();
                response.IsValid = true; response.Id = rt.id;
            }
            else { existing.Name = model.Name; existing.NameAr = model.NameAr; await _db.SaveChangesAsync(); response.IsValid = true; }
        }
        catch (Exception ex) { response.IsValid = false; response.Message = ex.Message; }
        return response;
    }

    public async Task<BaseResponse> AddUpdateQueueWindow(string userName, QueueWindowDTO model)
    {
        var response = new BaseResponse();
        try
        {
            var existing = model.id > 0 ? await _db.QueueWindows.FindAsync(model.id) : null;
            if (existing == null)
            {
                var w = new QueueWindow { Name = model.Name, NameAr = model.NameAr, orgId = model.orgId, isActive = model.isActive, ClinicId = model.ClinicId, IsReception = model.IsReception, DepartmentId = model.DepartmentId, QueueId = model.QueueId };
                _db.QueueWindows.Add(w);
                await _db.SaveChangesAsync();
                response.IsValid = true; response.Id = w.id;
            }
            else { existing.Name = model.Name; existing.NameAr = model.NameAr; existing.isActive = model.isActive; await _db.SaveChangesAsync(); response.IsValid = true; }
        }
        catch (Exception ex) { response.IsValid = false; response.Message = ex.Message; }
        return response;
    }

    public async Task<BaseResponse> AssignEmployeeToWindow(string userName, int windowId)
    {
        var window = await _db.QueueWindows.FindAsync(windowId);
        if (window == null) return new BaseResponse { IsValid = false, Message = "Window not found" };
        window.AssignedEmployee = userName;
        await _db.SaveChangesAsync();
        return new BaseResponse { IsValid = true, Message = "Assigned", ArMessage = "تم التعيين" };
    }

    public async Task<BaseResponse> AddPatientToQueue(string userName, QueuePatientDTO model)
    {
        var response = new BaseResponse();
        try
        {
            var patient = new QueuePatient
            {
                MRN = model.MRN, NationalId = model.NationalId, RandomId = GenerateRandomId(),
                QueueId = model.QueueId, QueueStatusId = model.QueueStatusId,
                QueueRequestTypeId = model.QueueRequestTypeId, ClinicId = model.ClinicId,
                DepartmentId = model.DepartmentId, ArrivalTime = DateTime.Now, LatestUpdate = DateTime.Now
            };
            _db.QueuePatients.Add(patient);
            await _db.SaveChangesAsync();

            _db.QueuePatientLogs.Add(new QueuePatientLog
            {
                Action = "Added", QueueId = model.QueueId, QueuePatientId = patient.Id,
                RandomId = patient.RandomId, ActionUser = userName, ActionTime = DateTime.Now
            });
            await _db.SaveChangesAsync();

            response.IsValid = true; response.Id = patient.Id;
            response.Message = patient.RandomId;
        }
        catch (Exception ex) { _logger.LogError(ex, "AddPatientToQueue"); response.IsValid = false; response.Message = ex.Message; }
        return response;
    }

    public async Task<BaseResponse> UpdatePatientQueueStatus(string userName, long patientQueueId)
    {
        var patient = await _db.QueuePatients.FindAsync(patientQueueId);
        if (patient == null) return new BaseResponse { IsValid = false, Message = "Patient not found" };

        var statuses = await _db.QueueStatuses.Where(s => s.QueueId == patient.QueueId && s.isActive)
            .OrderBy(s => s.sorting).ToListAsync();
        var current = statuses.FirstOrDefault(s => s.id == patient.QueueStatusId);
        var next = current != null ? statuses.FirstOrDefault(s => s.sorting > current.sorting) : null;

        if (next != null)
        {
            patient.QueueStatusId = next.id;
            patient.LatestUpdate = DateTime.Now;
            _db.QueuePatientLogs.Add(new QueuePatientLog { Action = $"Status → {next.Name}", QueueId = patient.QueueId, QueuePatientId = patient.Id, RandomId = patient.RandomId, ActionUser = userName, ActionTime = DateTime.Now });
            await _db.SaveChangesAsync();
        }

        return new BaseResponse { IsValid = true, Message = next?.Name ?? "Status updated" };
    }

    public async Task<BaseResponse> CallPatientInQueue(string userName, long patientQueueId)
    {
        var patient = await _db.QueuePatients.FindAsync(patientQueueId);
        if (patient == null) return new BaseResponse { IsValid = false, Message = "Patient not found" };

        _db.QueuePatientLogs.Add(new QueuePatientLog { Action = "Called", QueueId = patient.QueueId, QueuePatientId = patient.Id, RandomId = patient.RandomId, ActionUser = userName, ActionTime = DateTime.Now });
        patient.LatestUpdate = DateTime.Now;
        await _db.SaveChangesAsync();

        // Firebase notification (optional — requires Firebase config)
        _ = Task.Run(() => SendFirebaseNotificationAsync(patient.MRN ?? "", patient.QueueId));

        return new BaseResponse { IsValid = true, Message = "Patient called", ArMessage = "تم استدعاء المريض" };
    }

    private async Task SendFirebaseNotificationAsync(string mrn, int queueId)
    {
        try
        {
            var firebaseApp = FirebaseAdmin.FirebaseApp.DefaultInstance;
            if (firebaseApp == null) return;
            var messaging = FirebaseMessaging.GetMessaging(firebaseApp);
            await messaging.SendAsync(new Message
            {
                Notification = new Notification { Title = "Queue Update", Body = $"Your turn - Queue #{queueId}" },
                Topic = $"queue_{queueId}"
            });
        }
        catch (Exception ex) { _logger.LogWarning(ex, "Firebase notification failed"); }
    }

    public async Task<List<QueueDTO>> GetQueues()
    {
        var queues = await _db.Queues.Where(q => q.isActive).ToListAsync();
        return queues.Select(QueueDTO.FromEntity).ToList();
    }

    public async Task<QueueDetailsResponse> GetQueueDetails(int queueId, List<string>? clinicIds = null, bool? isReception = null)
    {
        var queue = await _db.Queues.FirstOrDefaultAsync(q => q.id == queueId);
        if (queue == null) return new QueueDetailsResponse { IsValid = false, Message = "Queue not found" };

        var windowQuery = _db.QueueWindows.Where(w => w.QueueId == queueId && w.isActive);
        if (clinicIds?.Any() == true) windowQuery = windowQuery.Where(w => w.ClinicId != null && clinicIds.Contains(w.ClinicId));
        if (isReception.HasValue) windowQuery = windowQuery.Where(w => w.IsReception == isReception.Value);

        var statuses = await _db.QueueStatuses.Where(s => s.QueueId == queueId && s.isActive).OrderBy(s => s.sorting).ToListAsync();
        var requestTypes = await _db.QueueRequestTypes.Where(r => r.QueueId == queueId && r.isActive).ToListAsync();

        return new QueueDetailsResponse
        {
            IsValid = true, Queue = QueueDTO.FromEntity(queue),
            Windows = (await windowQuery.ToListAsync()).Select(QueueWindowDTO.FromEntity).ToList(),
            Statuses = statuses.Select(s => new DTOs.QueueStatus { id = s.id, Name = s.Name, NameAr = s.NameAr, sorting = s.sorting, isActive = s.isActive, QueueId = s.QueueId }).ToList(),
            RequestTypes = requestTypes.Select(r => new DTOs.QueueRequestType { id = r.id, Name = r.Name, NameAr = r.NameAr, isActive = r.isActive, QueueId = r.QueueId }).ToList()
        };
    }

    public async Task<PatientsInQueueResponse> GetTodayPatientsInQueue(int queueId, List<string>? clinicIds = null, List<string>? departmentIds = null)
    {
        var today = DateTime.Today;
        var query = _db.QueuePatients.Where(p => p.QueueId == queueId && p.ArrivalTime >= today);

        if (clinicIds?.Any() == true) query = query.Where(p => p.ClinicId != null && clinicIds.Contains(p.ClinicId));
        if (departmentIds?.Any() == true) query = query.Where(p => p.DepartmentId.HasValue && departmentIds.Contains(p.DepartmentId.Value.ToString()));

        var patients = await query.OrderBy(p => p.ArrivalTime).ToListAsync();
        return new PatientsInQueueResponse
        {
            IsValid = true,
            QueuePatients = patients.Select(QueuePatientDTO.FromEntity).ToList()
        };
    }

    public async Task<List<DTOs.QueueStatus>> GetQueueStatusList(int queueId)
    {
        var statuses = await _db.QueueStatuses.Where(s => s.QueueId == queueId && s.isActive).OrderBy(s => s.sorting).ToListAsync();
        return statuses.Select(s => new DTOs.QueueStatus { id = s.id, Name = s.Name, NameAr = s.NameAr, sorting = s.sorting, isActive = s.isActive, QueueId = s.QueueId }).ToList();
    }

    public async Task<List<DTOs.QueueRequestType>> GetQueueRequestTypes(int queueId)
    {
        var rts = await _db.QueueRequestTypes.Where(r => r.QueueId == queueId && r.isActive).ToListAsync();
        return rts.Select(r => new DTOs.QueueRequestType { id = r.id, Name = r.Name, NameAr = r.NameAr, isActive = r.isActive, QueueId = r.QueueId }).ToList();
    }

    public async Task<QueuePatientDTO?> GetPatientInQueue(long patientId)
    {
        var p = await _db.QueuePatients.FindAsync(patientId);
        return p == null ? null : QueuePatientDTO.FromEntity(p);
    }

    public async Task<List<QueuePatientLog>> GetPatientLogs(int queueId)
    {
        return await _db.QueuePatientLogs.Where(l => l.QueueId == queueId)
            .OrderByDescending(l => l.ActionTime).Take(200).ToListAsync();
    }
}
