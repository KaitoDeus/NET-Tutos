using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/certificates")]
[Produces("application/json")]
public class CertificatesApiController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ICertificateService _certificateService;
    private readonly IMobileAuthService _mobileAuthService;

    public CertificatesApiController(
        AppDbContext context,
        ICertificateService certificateService,
        IMobileAuthService mobileAuthService)
    {
        _context = context;
        _certificateService = certificateService;
        _mobileAuthService = mobileAuthService;
    }

    private string? GetBearerUserId()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return null;
        var token = authHeader.Substring("Bearer ".Length).Trim();
        var (isValid, userId) = _mobileAuthService.ValidateToken(token);
        return isValid ? userId : null;
    }

    [HttpGet("verify/{code}")]
    public async Task<IActionResult> Verify(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return BadRequest(new { isFound = false, message = "Certificate code is required." });
        }

        var cert = await _certificateService.GetCertificateByCodeAsync(code.Trim());
        if (cert == null)
        {
            return NotFound(new { isFound = false, message = "Certificate not found." });
        }

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        return Ok(new
        {
            isFound = true,
            certificate = new
            {
                cert.CertificateCode,
                cert.CourseTitle,
                cert.StudentFullName,
                cert.FinalScore,
                cert.IssuedAt,
                verifyUrl = $"{baseUrl}/verify-certificate/{cert.CertificateCode}",
                pdfUrl = $"{baseUrl}/Certificate/DownloadPdf/{cert.CertificateCode}"
            }
        });
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMyCertificates()
    {
        var userId = GetBearerUserId();
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Authentication required." });
        }

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var certs = await _context.Certificates
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.IssuedAt)
            .Select(c => new
            {
                c.Id,
                c.CertificateCode,
                c.CourseTitle,
                c.StudentFullName,
                c.FinalScore,
                c.IssuedAt,
                verifyUrl = $"{baseUrl}/verify-certificate/{c.CertificateCode}",
                pdfUrl = $"{baseUrl}/Certificate/DownloadPdf/{c.CertificateCode}"
            })
            .ToListAsync();

        return Ok(certs);
    }
}
