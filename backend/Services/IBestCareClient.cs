using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QueingService.Services;

// ── DTOs matching RCHapi BestCare responses ───────────────────────────────────

public class BestCareMrnResult
{
    [JsonPropertyName("isValid")] public bool IsValid { get; set; }
    [JsonPropertyName("message")] public string? Message { get; set; }
    [JsonPropertyName("arMessage")] public string? ArMessage { get; set; }
}

public class BestCareMedicalFile
{
    [JsonPropertyName("isValid")] public bool IsValid { get; set; }
    [JsonPropertyName("elg")] public string? Elg { get; set; }
    [JsonPropertyName("phone")] public string? Phone { get; set; }
    [JsonPropertyName("message")] public string? Message { get; set; }
}

public class BestCareVisit
{
    [JsonPropertyName("APPOINTMENTID")] public string AppointmentId { get; set; } = string.Empty;
    [JsonPropertyName("FACILITYID")]    public string FacilityId { get; set; } = string.Empty;
    [JsonPropertyName("CLINICID")]      public string ClinicId { get; set; } = string.Empty;
    [JsonPropertyName("CLINICNAMEAR")]  public string ClinicNameAr { get; set; } = string.Empty;
    [JsonPropertyName("CLINICNAMEEN")]  public string ClinicNameEn { get; set; } = string.Empty;
    [JsonPropertyName("DOCTORID")]      public string DoctorId { get; set; } = string.Empty;
    [JsonPropertyName("DOCTORNAMEAR")]  public string DoctorNameAr { get; set; } = string.Empty;
    [JsonPropertyName("DOCTORNAMEEN")]  public string DoctorNameEn { get; set; } = string.Empty;
    [JsonPropertyName("VISITDATE")]     public string VisitDate { get; set; } = string.Empty;
    [JsonPropertyName("BOOKINGTIMESLOTVALUE")] public string BookingTimeSlot { get; set; } = string.Empty;
    [JsonPropertyName("STATUS")]        public string Status { get; set; } = string.Empty;
}

public class BestCareUpcomingVisitsResult
{
    [JsonPropertyName("isValid")] public bool IsValid { get; set; }
    [JsonPropertyName("visits")] public List<BestCareVisit> Visits { get; set; } = [];
}

public class BestCareCheckInResult
{
    [JsonPropertyName("isValid")] public bool IsValid { get; set; }
    [JsonPropertyName("message")] public string? Message { get; set; }
}

internal class RchApiTokenResponse
{
    [JsonPropertyName("token")] public string Token { get; set; } = string.Empty;
}

// ── Interface ─────────────────────────────────────────────────────────────────

public interface IBestCareClient
{
    Task<BestCareMrnResult?> GetMrnAsync(string nationalId, int orgId);
    Task<BestCareMedicalFile?> GetMedicalFileAsync(string mrn, int orgId);
    Task<BestCareUpcomingVisitsResult?> GetUpcomingVisitsAsync(string mrn, int orgId);
    Task<BestCareCheckInResult?> CheckInAsync(string mrn, int orgId, string appointmentId);
}

// ── HTTP implementation ───────────────────────────────────────────────────────

public class RchApiBestCareClient : IBestCareClient
{
    private readonly HttpClient _http;
    private readonly ILogger<RchApiBestCareClient> _logger;
    private readonly string _username;
    private readonly string _password;

    private static string? _cachedToken;
    private static DateTime _tokenExpiry = DateTime.MinValue;
    private static readonly SemaphoreSlim _tokenLock = new(1, 1);

    private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    public RchApiBestCareClient(HttpClient http, IConfiguration config, ILogger<RchApiBestCareClient> logger)
    {
        _http = http;
        _logger = logger;
        _username = config["RchApi:ServiceAccount:Username"]!;
        _password = config["RchApi:ServiceAccount:Password"]!;
    }

    private async Task<string> GetTokenAsync()
    {
        if (_cachedToken != null && DateTime.Now < _tokenExpiry) return _cachedToken;
        await _tokenLock.WaitAsync();
        try
        {
            if (_cachedToken != null && DateTime.Now < _tokenExpiry) return _cachedToken;
            var res = await _http.PostAsJsonAsync("api/Account/login", new { username = _username, password = _password });
            res.EnsureSuccessStatusCode();
            var result = await res.Content.ReadFromJsonAsync<RchApiTokenResponse>(_json);
            _cachedToken = result!.Token;
            _tokenExpiry = DateTime.Now.AddMinutes(55);
            _logger.LogInformation("[RchApi] Token acquired");
            return _cachedToken;
        }
        finally { _tokenLock.Release(); }
    }

    private async Task<T?> GetWithAuthAsync<T>(string url)
    {
        var token = await GetTokenAsync();
        var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await _http.SendAsync(req);
        if (res.StatusCode == HttpStatusCode.Unauthorized)
        {
            _cachedToken = null;
            token = await GetTokenAsync();
            req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            res = await _http.SendAsync(req);
        }
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<T>(_json);
    }

    private async Task<T?> PostWithAuthAsync<T>(string url, object body)
    {
        var token = await GetTokenAsync();
        var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body) };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var res = await _http.SendAsync(req);
        if (res.StatusCode == HttpStatusCode.Unauthorized)
        {
            _cachedToken = null;
            token = await GetTokenAsync();
            req = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(body) };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            res = await _http.SendAsync(req);
        }
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<T>(_json);
    }

    public async Task<BestCareMrnResult?> GetMrnAsync(string nationalId, int orgId)
    {
        try { return await GetWithAuthAsync<BestCareMrnResult>($"api/BestCare/qms/mrn?nid={Uri.EscapeDataString(nationalId)}&orgId={orgId}"); }
        catch (Exception ex) { _logger.LogError(ex, "[BestCare] GetMrn failed"); return null; }
    }

    public async Task<BestCareMedicalFile?> GetMedicalFileAsync(string mrn, int orgId)
    {
        try { return await GetWithAuthAsync<BestCareMedicalFile>($"api/BestCare/qms/medical-file?mrn={Uri.EscapeDataString(mrn)}&orgId={orgId}"); }
        catch (Exception ex) { _logger.LogError(ex, "[BestCare] GetMedicalFile failed"); return null; }
    }

    public async Task<BestCareUpcomingVisitsResult?> GetUpcomingVisitsAsync(string mrn, int orgId)
    {
        try { return await GetWithAuthAsync<BestCareUpcomingVisitsResult>($"api/BestCare/qms/upcoming-visit?mrn={Uri.EscapeDataString(mrn)}&orgId={orgId}"); }
        catch (Exception ex) { _logger.LogError(ex, "[BestCare] GetUpcomingVisits failed"); return null; }
    }

    public async Task<BestCareCheckInResult?> CheckInAsync(string mrn, int orgId, string appointmentId)
    {
        try { return await PostWithAuthAsync<BestCareCheckInResult>("api/BestCare/qms/checkin", new { Mrn = mrn, OrgId = orgId, AppointmentId = appointmentId }); }
        catch (Exception ex) { _logger.LogError(ex, "[BestCare] CheckIn failed"); return null; }
    }
}

// ── Mock for development ──────────────────────────────────────────────────────

public class MockBestCareClient : IBestCareClient
{
    public Task<BestCareMrnResult?> GetMrnAsync(string nationalId, int orgId) =>
        Task.FromResult<BestCareMrnResult?>(new() { IsValid = true, Message = $"MRN-{nationalId[^4..]}" });

    public Task<BestCareMedicalFile?> GetMedicalFileAsync(string mrn, int orgId) =>
        Task.FromResult<BestCareMedicalFile?>(new() { IsValid = true, Elg = "EX", Phone = "0500000000" });

    public Task<BestCareUpcomingVisitsResult?> GetUpcomingVisitsAsync(string mrn, int orgId) =>
        Task.FromResult<BestCareUpcomingVisitsResult?>(new()
        {
            IsValid = true,
            Visits = [new() { AppointmentId = $"APT-001", ClinicId = "C01", ClinicNameAr = "عيادة اختبار", ClinicNameEn = "Test Clinic", DoctorNameAr = "د. اختبار", VisitDate = DateTime.Today.ToString("yyyyMMdd"), BookingTimeSlot = DateTime.Now.AddMinutes(30).ToString("HHmm") }]
        });

    public Task<BestCareCheckInResult?> CheckInAsync(string mrn, int orgId, string appointmentId) =>
        Task.FromResult<BestCareCheckInResult?>(new() { IsValid = true, Message = "Checked in (mock)" });
}
