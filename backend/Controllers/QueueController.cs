using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using QueingService.DTOs;
using QueingService.Services;

namespace QueingService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queue;
    public QueueController(IQueueService queue) => _queue = queue;

    private string Username => User.FindFirstValue(ClaimTypes.Name) ?? "system";

    // ── Queues ────────────────────────────────────────────────────────────
    [HttpGet("AllQueues")]
    public async Task<IActionResult> AllQueues() => Ok(await _queue.GetQueues());

    [AllowAnonymous]
    [HttpGet("Queue/{queueId}")]
    public async Task<IActionResult> GetQueue(int queueId,
        [FromQuery] List<string>? clinicIds, [FromQuery] bool? isReception) =>
        Ok(await _queue.GetQueueDetails(queueId, clinicIds, isReception));

    [HttpPost("Queue")]
    public async Task<IActionResult> AddUpdateQueue([FromBody] QueueDTO model) =>
        Ok(await _queue.AddUpdateQueue(Username, model));

    [HttpDelete("Queue/{queueId}")]
    public async Task<IActionResult> DeleteQueue(int queueId) =>
        Ok(await _queue.DeleteQueue(queueId));

    [HttpPatch("Queue/{queueId}/toggle")]
    public async Task<IActionResult> ToggleQueue(int queueId) =>
        Ok(await _queue.ToggleQueueActive(queueId));

    // ── Statuses ──────────────────────────────────────────────────────────
    [HttpPost("QueueStatus")]
    public async Task<IActionResult> AddUpdateStatus([FromBody] QueueStatus model) =>
        Ok(await _queue.AddUpdateQueueStatus(Username, model));

    [HttpDelete("QueueStatus/{id}")]
    public async Task<IActionResult> DeleteStatus(int id) =>
        Ok(await _queue.DeleteQueueStatus(id));

    // ── Request Types ─────────────────────────────────────────────────────
    [HttpGet("QueueRequestTypes/{queueId}")]
    public async Task<IActionResult> GetRequestTypes(int queueId) =>
        Ok(await _queue.GetQueueRequestTypes(queueId));

    [HttpPost("QueueRequestType")]
    public async Task<IActionResult> AddUpdateRequestType([FromBody] QueueRequestType model) =>
        Ok(await _queue.AddUpdateQueueRequestType(Username, model));

    [HttpDelete("QueueRequestType/{id}")]
    public async Task<IActionResult> DeleteRequestType(int id) =>
        Ok(await _queue.DeleteQueueRequestType(id));

    // ── Windows ───────────────────────────────────────────────────────────
    [HttpPost("QueueWindow")]
    public async Task<IActionResult> AddUpdateWindow([FromBody] QueueWindowDTO model) =>
        Ok(await _queue.AddUpdateQueueWindow(Username, model));

    [HttpDelete("QueueWindow/{id}")]
    public async Task<IActionResult> DeleteWindow(int id) =>
        Ok(await _queue.DeleteQueueWindow(id));

    [HttpPost("AssignEmployeeToRoom/{windowId}")]
    public async Task<IActionResult> AssignEmployee(int windowId) =>
        Ok(await _queue.AssignEmployeeToWindow(Username, windowId));

    // ── Patients ──────────────────────────────────────────────────────────
    [AllowAnonymous]
    [HttpGet("TodayPatients/{queueId}")]
    public async Task<IActionResult> TodayPatients(int queueId,
        [FromQuery] List<string>? clinicIds, [FromQuery] List<string>? departmentIds) =>
        Ok(await _queue.GetTodayPatientsInQueue(queueId, clinicIds, departmentIds));

    [AllowAnonymous]
    [HttpGet("CheckDuplicate")]
    public async Task<IActionResult> CheckDuplicate([FromQuery] string nationalId, [FromQuery] int queueId) =>
        Ok(new { isDuplicate = await _queue.IsDuplicatePatient(nationalId, queueId) });

    [AllowAnonymous]
    [HttpPost("QueuePatient")]
    public async Task<IActionResult> AddPatient([FromBody] QueuePatientDTO model)
    {
        if (!string.IsNullOrEmpty(model.NationalId) &&
            await _queue.IsDuplicatePatient(model.NationalId, model.QueueId))
            return Ok(new { IsValid = false, Message = "Patient is already in queue", ArMessage = "المريض مسجل بالفعل في الدور" });
        return Ok(await _queue.AddPatientToQueue(Username, model));
    }

    [HttpPut("QueuePatient")]
    public async Task<IActionResult> UpdatePatient([FromBody] QueuePatientDTO model) =>
        Ok(await _queue.UpdatePatient(Username, model));

    [HttpDelete("QueuePatient/{patientId}")]
    public async Task<IActionResult> RemovePatient(long patientId) =>
        Ok(await _queue.RemovePatientFromQueue(Username, patientId));

    [HttpPost("UpdateStatus/{patientId}")]
    public async Task<IActionResult> UpdateStatus(long patientId) =>
        Ok(await _queue.UpdatePatientQueueStatus(Username, patientId));

    [HttpPost("CallPatient/{patientId}")]
    public async Task<IActionResult> CallPatient(long patientId) =>
        Ok(await _queue.CallPatientInQueue(Username, patientId));

    // ── Logs ──────────────────────────────────────────────────────────────
    [AllowAnonymous]
    [HttpGet("QueueLog/{queueId}")]
    public async Task<IActionResult> GetLog(int queueId) =>
        Ok(await _queue.GetPatientLogs(queueId));

    [AllowAnonymous]
    [HttpGet("QueueRequestStatus/{queueId}")]
    public async Task<IActionResult> GetRequestStatus(int queueId) =>
        Ok(new { statuses = await _queue.GetQueueStatusList(queueId), requestTypes = await _queue.GetQueueRequestTypes(queueId) });
}
