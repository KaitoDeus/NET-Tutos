using System.ComponentModel.DataAnnotations;
using NET_Tutos.Models.Entities;

namespace NET_Tutos.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [Display(Name = "Họ và tên")]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ email")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [StringLength(100, ErrorMessage = "Mật khẩu phải từ {2} đến {1} ký tự", MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Xác nhận mật khẩu")]
    [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "Đồng ý điều khoản")]
    public bool AgreeToTerms { get; set; } = true;
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ghi nhớ đăng nhập")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ email")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
    [StringLength(100, ErrorMessage = "Mật khẩu phải từ {2} đến {1} ký tự", MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu mới")]
    public string NewPassword { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Xác nhận mật khẩu")]
    [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class CategoryProgressItem
{
    public Category Category { get; set; } = null!;
    public int CompletedCount { get; set; }
    public int TotalCount { get; set; }
    public double Percentage => TotalCount > 0 ? Math.Round((double)CompletedCount * 100 / TotalCount, 1) : 0;
}

public class StudentProfileViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public int TotalCompletedLessons { get; set; }
    public int TotalLessons { get; set; }
    public double OverallProgressPercentage => TotalLessons > 0 ? Math.Round((double)TotalCompletedLessons * 100 / TotalLessons, 1) : 0;
    public List<CategoryProgressItem> CategoryProgresses { get; set; } = new();
    public List<UserLessonProgress> RecentCompletedLessons { get; set; } = new();
    public Tutorial? LastAccessedTutorial { get; set; }
    public List<Certificate> Certificates { get; set; } = new();
    public List<QuizAttempt> RecentQuizAttempts { get; set; } = new();
    public List<string> LinkedExternalProviders { get; set; } = new();
    public bool TwoFactorEnabled { get; set; }
    public int RecoveryCodesLeft { get; set; }
}

public class TwoFactorStatusViewModel
{
    public bool HasAuthenticator { get; set; }
    public bool IsTwoFactorEnabled { get; set; }
    public bool IsMachineRemembered { get; set; }
    public int RecoveryCodesLeft { get; set; }
    public bool IsAdmin { get; set; }
    public bool RequireAdminMfa { get; set; }
    public string[]? RecoveryCodes { get; set; }
}

public class EnableAuthenticatorViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã xác thực 6 chữ số")]
    [StringLength(7, MinimumLength = 6, ErrorMessage = "Mã xác thực gồm 6 chữ số")]
    [DataType(DataType.Text)]
    public string Code { get; set; } = string.Empty;

    public string SharedKey { get; set; } = string.Empty;
    public string AuthenticatorUri { get; set; } = string.Empty;
    public string[]? RecoveryCodes { get; set; }
}

public class LoginWith2faViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã xác thực 6 chữ số")]
    [StringLength(7, MinimumLength = 6, ErrorMessage = "Mã xác thực gồm 6 chữ số")]
    [DataType(DataType.Text)]
    public string TwoFactorCode { get; set; } = string.Empty;

    public bool RememberMachine { get; set; }
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class LoginWithRecoveryCodeViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã khôi phục")]
    [DataType(DataType.Text)]
    public string RecoveryCode { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public class ExternalOAuthConfig
{
    public bool IsGitHubConfigured { get; init; }
    public bool IsGoogleConfigured { get; init; }

    public bool IsProviderConfigured(string provider) =>
        provider.Equals("GitHub", StringComparison.OrdinalIgnoreCase) ? IsGitHubConfigured :
        provider.Equals("Google", StringComparison.OrdinalIgnoreCase) ? IsGoogleConfigured : false;
}
