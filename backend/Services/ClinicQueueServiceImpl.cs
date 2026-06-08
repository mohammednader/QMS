using Microsoft.EntityFrameworkCore;
using QueingService.Data;
using QueingService.DTOs;
using QueingService.Models;

namespace QueingService.Services;

/// <summary>
/// Handles patient queue registration via HIS (BestCare) integration.
/// Calls RCHapi BestCare endpoints to verify MRN, medical file coverage,
/// and check in the appointment before adding to queue.
/// </summary>
public class ClinicQueueServiceImpl : IClinicQueueService
{
    private readonly QueueDbContext _db;
    private readonly IBestCareClient _bestCare;
    private readonly IQueueService _queue;
    private readonly ILogger<ClinicQueueServiceImpl> _logger;

    public ClinicQueueServiceImpl(QueueDbContext db, IBestCareClient bestCare, IQueueService queue, ILogger<ClinicQueueServiceImpl> logger)
    {
        _db = db;
        _bestCare = bestCare;
        _queue = queue;
        _logger = logger;
    }

    public async Task<ClinicQueuePatientDTO> AddPatientToQueue(ClinicQueueDTO model)
    {
        var response = new ClinicQueuePatientDTO();

        if (string.IsNullOrWhiteSpace(model.nationalId))
        {
            response.IsValid = false;
            response.Message = "National ID is required";
            response.ArMessage = "رقم الهوية مطلوب";
            return response;
        }

        var orgId = model.orgId ?? 1;

        // ── MRN lookup ────────────────────────────────────────────────────────
        var mrnResult = await _bestCare.GetMrnAsync(model.nationalId, orgId);
        if (mrnResult == null || !mrnResult.IsValid)
        {
            response.IsValid = false;
            response.Message = mrnResult?.Message ?? "Unable to retrieve MRN";
            response.ArMessage = mrnResult?.ArMessage ?? "تعذر الحصول على الرقم الطبي";
            return response;
        }
        var mrn = mrnResult.Message ?? model.nationalId;

        // ── Medical file ──────────────────────────────────────────────────────
        var medFile = await _bestCare.GetMedicalFileAsync(mrn, orgId);
        if (medFile == null || !medFile.IsValid)
        {
            response.IsValid = false;
            response.Message = "Unable to retrieve medical file";
            response.ArMessage = "تعذر جلب الملف الطبي";
            return response;
        }

        // ── Get upcoming visit (if EX coverage) ───────────────────────────────
        string? clinicId = null;
        string? clinicNameAr = null;
        string? clinicNameEn = null;
        string? doctorNameAr = null;
        string? appointmentId = null;

        var isEx = string.Equals(medFile.Elg, "EX", StringComparison.OrdinalIgnoreCase);
        if (isEx)
        {
            var visits = await _bestCare.GetUpcomingVisitsAsync(mrn, orgId);
            var visit = visits?.Visits?.FirstOrDefault();
            if (visit != null)
            {
                clinicId = visit.ClinicId;
                clinicNameAr = visit.ClinicNameAr;
                clinicNameEn = visit.ClinicNameEn;
                doctorNameAr = visit.DoctorNameAr;
                appointmentId = visit.AppointmentId;

                // Auto check-in with BestCare
                if (!string.IsNullOrEmpty(appointmentId))
                    _ = Task.Run(() => _bestCare.CheckInAsync(mrn, orgId, appointmentId));
            }
        }

        // ── Get first queue status ────────────────────────────────────────────
        var firstStatus = await _db.QueueStatuses
            .Where(s => s.QueueId == model.queueId && s.isActive)
            .OrderBy(s => s.sorting)
            .FirstOrDefaultAsync();

        // ── Default request type ──────────────────────────────────────────────
        var defaultRequestType = await _db.QueueRequestTypes
            .FirstOrDefaultAsync(r => r.QueueId == model.queueId && r.isActive);

        // ── Add to queue ──────────────────────────────────────────────────────
        var addResult = await _queue.AddPatientToQueue("clinic-system", new QueuePatientDTO
        {
            MRN = mrn, NationalId = model.nationalId, QueueId = model.queueId,
            QueueStatusId = firstStatus?.id ?? 1, QueueRequestTypeId = defaultRequestType?.id ?? 1,
            ClinicId = clinicId, ArrivalTime = DateTime.Now
        });

        response.IsValid = addResult.IsValid;
        response.PatientQueueId = addResult.Id;
        response.QueueId = model.queueId;
        response.MRN = mrn;
        response.RandomId = addResult.Message;
        response.QueueStatusName = firstStatus?.Name;
        response.ArrivalTime = DateTime.Now;
        response.ClinicId = clinicId;
        response.ClinicNameAr = clinicNameAr;
        response.ClinicNameEn = clinicNameEn;
        response.DoctorNameAr = doctorNameAr;
        response.Message = addResult.IsValid ? "Added to queue" : addResult.Message;
        response.ArMessage = addResult.IsValid ? "تمت إضافتك للدور" : addResult.ArMessage;

        return response;
    }

    public async Task<object> GetQueueRequestStatus(int queueId)
    {
        var statuses = await _queue.GetQueueStatusList(queueId);
        var requestTypes = await _queue.GetQueueRequestTypes(queueId);
        return new { statuses, requestTypes };
    }
}
