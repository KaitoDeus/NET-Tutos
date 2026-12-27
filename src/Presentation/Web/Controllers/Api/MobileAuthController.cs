using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NET_Tutos.Data;
using NET_Tutos.Models.DTOs.Mobile;
using NET_Tutos.Models.Entities;
using NET_Tutos.Services;

namespace NET_Tutos.Controllers.Api;

[ApiController]
[Route("api/mobile/auth")]
public class MobileAuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IMobileAuthService _mobileAuthService;
    private readonly AppDbContext _context;

    public MobileAuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IMobileAuthService mobileAuthService,
        AppDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _mobileAuthService = mobileAuthService;
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] MobileLoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UsernameOrEmail) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = "Tên đăng nhập hoặc mật khẩu không được để trống."
            });
        }

        var user = await _userManager.FindByEmailAsync(request.UsernameOrEmail) 
                   ?? await _userManager.FindByNameAsync(request.UsernameOrEmail);

        if (user == null)
        {
            return Unauthorized(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = "Tài khoản hoặc mật khẩu không chính xác."
            });
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (result.IsLockedOut)
        {
            return StatusCode(StatusCodes.Status423Locked, new MobileAuthResponse
            {
                IsSuccess = false,
                Message = "Tài khoản tạm thời bị khóa do đăng nhập sai quá nhiều lần."
            });
        }
        if (!result.Succeeded)
        {
            return Unauthorized(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = "Tài khoản hoặc mật khẩu không chính xác."
            });
        }

        if (await _userManager.GetTwoFactorEnabledAsync(user))
        {
            var challengeToken = _mobileAuthService.GenerateTwoFactorChallengeToken(user);
            bool isEn = HttpContext.IsEnglish();
            return Ok(new MobileAuthResponse
            {
                IsSuccess = false,
                RequiresTwoFactor = true,
                TwoFactorToken = challengeToken,
                Message = isEn
                    ? "Enter the 6-digit authenticator code or a recovery code."
                    : "Vui lòng nhập mã xác thực 6 số từ ứng dụng Authenticator hoặc mã khôi phục."
            });
        }

        return Ok(await BuildSuccessAuthResponseAsync(user, "Đăng nhập thành công!"));
    }

    [HttpPost("verify-2fa")]
    public async Task<IActionResult> VerifyTwoFactor([FromBody] MobileVerifyTwoFactorRequest request)
    {
        bool isEn = HttpContext.IsEnglish();
        if (string.IsNullOrWhiteSpace(request.TwoFactorToken) || string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest(new MobileAuthResponse
            {
                IsSuccess = false,
                RequiresTwoFactor = true,
                Message = isEn ? "Challenge token and verification code are required." : "Thiếu token xác thực hoặc mã 2FA."
            });
        }

        var (isValid, userId) = _mobileAuthService.ValidateTwoFactorChallengeToken(request.TwoFactorToken);
        if (!isValid || string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = isEn ? "Two-factor session expired. Please sign in again." : "Phiên xác thực 2FA đã hết hạn. Vui lòng đăng nhập lại."
            });
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Unauthorized(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = isEn ? "Account not found." : "Không tìm thấy tài khoản."
            });
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return StatusCode(StatusCodes.Status423Locked, new MobileAuthResponse
            {
                IsSuccess = false,
                Message = isEn
                    ? "Account is temporarily locked due to too many failed attempts."
                    : "Tài khoản tạm thời bị khóa do nhập sai quá nhiều lần."
            });
        }

        bool verified;
        if (request.IsRecoveryCode)
        {
            // ASP.NET Core Identity recovery codes keep their hyphen separator (e.g. XXXXX-YYYYY).
            var normalizedRecoveryCode = request.Code.Replace(" ", string.Empty).Trim();
            var redeemResult = await _userManager.RedeemTwoFactorRecoveryCodeAsync(user, normalizedRecoveryCode);
            verified = redeemResult.Succeeded;
        }
        else
        {
            var normalizedCode = request.Code.Replace(" ", string.Empty).Replace("-", string.Empty).Trim();
            verified = await _userManager.VerifyTwoFactorTokenAsync(
                user,
                _userManager.Options.Tokens.AuthenticatorTokenProvider,
                normalizedCode);
        }

        if (!verified)
        {
            await _userManager.AccessFailedAsync(user);
            return Unauthorized(new MobileAuthResponse
            {
                IsSuccess = false,
                RequiresTwoFactor = true,
                Message = isEn
                    ? "Invalid verification or recovery code."
                    : "Mã xác thực hoặc mã khôi phục không chính xác."
            });
        }

        await _userManager.ResetAccessFailedCountAsync(user);
        return Ok(await BuildSuccessAuthResponseAsync(user, isEn ? "Sign in successful!" : "Đăng nhập thành công!"));
    }

    private async Task<MobileAuthResponse> BuildSuccessAuthResponseAsync(ApplicationUser user, string message)
    {
        var token = _mobileAuthService.GenerateToken(user);
        var completedCount = await _context.UserLessonProgresses
            .CountAsync(p => p.UserId == user.Id && p.IsCompleted);

        var userDto = new MobileUserDto
        {
            Id = user.Id,
            Username = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            FullName = !string.IsNullOrEmpty(user.FullName) ? user.FullName : (user.UserName ?? "Học viên"),
            AvatarUrl = user.AvatarUrl ?? string.Empty,
            TotalXp = user.ExperiencePoints,
            Level = Math.Max(1, (user.ExperiencePoints / 100) + 1),
            StreakDays = user.CurrentStreak,
            CompletedLessonsCount = completedCount
        };

        return new MobileAuthResponse
        {
            IsSuccess = true,
            Message = message,
            Token = token,
            User = userDto
        };
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] MobileRegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || 
            string.IsNullOrWhiteSpace(request.Email) || 
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = "Vui lòng nhập đầy đủ thông tin bắt buộc."
            });
        }

        var existingUser = await _userManager.FindByNameAsync(request.Username);
        if (existingUser != null)
        {
            return BadRequest(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = "Tên tài khoản này đã được sử dụng."
            });
        }

        var existingEmail = await _userManager.FindByEmailAsync(request.Email);
        if (existingEmail != null)
        {
            return BadRequest(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = "Email này đã được đăng ký tài khoản."
            });
        }

        var user = new ApplicationUser
        {
            UserName = request.Username,
            Email = request.Email,
            FullName = !string.IsNullOrWhiteSpace(request.FullName) ? request.FullName : request.Username,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var firstError = createResult.Errors.FirstOrDefault()?.Description ?? "Đăng ký không thành công.";
            return BadRequest(new MobileAuthResponse
            {
                IsSuccess = false,
                Message = firstError
            });
        }

        var token = _mobileAuthService.GenerateToken(user);

        var userDto = new MobileUserDto
        {
            Id = user.Id,
            Username = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            AvatarUrl = string.Empty,
            TotalXp = 0,
            Level = 1,
            StreakDays = 0,
            CompletedLessonsCount = 0
        };

        return Ok(new MobileAuthResponse
        {
            IsSuccess = true,
            Message = "Đăng ký tài khoản thành công!",
            Token = token,
            User = userDto
        });
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var authHeader = Request.Headers["Authorization"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Unauthorized(new { message = "Yêu cầu đăng nhập." });
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        var (isValid, userId) = _mobileAuthService.ValidateToken(token);
        if (!isValid || string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Phiên đăng nhập đã hết hạn hoặc không hợp lệ." });
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "Không tìm thấy người dùng." });
        }

        var completedCount = await _context.UserLessonProgresses
            .CountAsync(p => p.UserId == user.Id && p.IsCompleted);

        var userDto = new MobileUserDto
        {
            Id = user.Id,
            Username = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            FullName = !string.IsNullOrEmpty(user.FullName) ? user.FullName : (user.UserName ?? "Học viên"),
            AvatarUrl = user.AvatarUrl ?? string.Empty,
            TotalXp = user.ExperiencePoints,
            Level = Math.Max(1, (user.ExperiencePoints / 100) + 1),
            StreakDays = user.CurrentStreak,
            CompletedLessonsCount = completedCount
        };

        return Ok(userDto);
    }
}
