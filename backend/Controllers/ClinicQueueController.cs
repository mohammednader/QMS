using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueingService.DTOs;
using QueingService.Services;

namespace QueingService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClinicQueueController : ControllerBase
{
    private readonly IClinicQueueService _clinic;
    public ClinicQueueController(IClinicQueueService clinic) => _clinic = clinic;

    [AllowAnonymous]
    [HttpPost("ClinicQueuePatient")]
    public async Task<IActionResult> AddPatient([FromBody] ClinicQueueDTO model) =>
        Ok(await _clinic.AddPatientToQueue(model));
}
