using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IApiService _apiService;

    [ObservableProperty]
    private string usernameOrEmail = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool hasError;

    [ObservableProperty]
    private string serverUrl = string.Empty;

    [ObservableProperty]
    private bool isConfiguringServer;

    [ObservableProperty]
    private string usernameLabelText = string.Empty;

    [ObservableProperty]
    private string usernamePlaceholderText = string.Empty;

    [ObservableProperty]
    private string passwordLabelText = string.Empty;

    [ObservableProperty]
    private string passwordPlaceholderText = string.Empty;

    [ObservableProperty]
    private string loginButtonText = string.Empty;

    [ObservableProperty]
    private string guestButtonText = string.Empty;

    [ObservableProperty]
    private string serverConfigToggleText = string.Empty;

    [ObservableProperty]
    private string serverUrlLabelText = string.Empty;

    [ObservableProperty]
    private string saveServerUrlButtonText = string.Empty;

    public LoginViewModel(IApiService apiService)
    {
        _apiService = apiService;
        ServerUrl = _apiService.BaseUrl;
        RefreshLocalization();
    }

    public void RefreshLocalization()
    {
        var loc = MobileLocalizationService.Shared;
        Title = loc.T("Đăng nhập", "Sign In");
        UsernameLabelText = loc.T("Tài khoản hoặc Email", "Username or Email");
        UsernamePlaceholderText = loc.T("vd: student@nettutos.com", "e.g., student@nettutos.com");
        PasswordLabelText = loc.T("Mật khẩu", "Password");
        PasswordPlaceholderText = loc.T("Nhập mật khẩu của bạn...", "Enter your password...");
        LoginButtonText = loc.T("Đăng Nhập Ngay", "Sign In Now");
        GuestButtonText = loc.T("Khám Phá Dưới Tên Khách", "Continue as Guest");
        ServerConfigToggleText = loc.T("⚙ Cấu hình địa chỉ máy chủ API", "⚙ Configure API server URL");
        ServerUrlLabelText = loc.T("Địa chỉ máy chủ Web API:", "Web API server URL:");
        SaveServerUrlButtonText = loc.T("Lưu địa chỉ máy chủ", "Save server URL");
    }

    [RelayCommand]
    public async Task LoginAsync()
    {
        if (IsBusy) return;

        if (string.IsNullOrWhiteSpace(UsernameOrEmail) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = MobileLocalizationService.Shared.T(
                "Vui lòng nhập tên đăng nhập và mật khẩu.",
                "Please enter your username and password.");
            HasError = true;
            return;
        }

        IsBusy = true;
        HasError = false;

        try
        {
            var loc = MobileLocalizationService.Shared;
            var result = await _apiService.LoginAsync(UsernameOrEmail.Trim(), Password);
            if (result.IsSuccess)
            {
                await Shell.Current.DisplayAlertAsync(
                    loc.T("Thành công", "Success"),
                    loc.T("Đăng nhập thành công! Chào mừng bạn trở lại.", "Signed in successfully! Welcome back."),
                    "OK");
                await Shell.Current.GoToAsync("//home");
            }
            else
            {
                ErrorMessage = result.Message;
                HasError = true;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = MobileLocalizationService.Shared.T(
                $"Lỗi kết nối: {ex.Message}",
                $"Connection error: {ex.Message}");
            HasError = true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public void ToggleServerConfig()
    {
        IsConfiguringServer = !IsConfiguringServer;
    }

    [RelayCommand]
    public async Task SaveServerUrlAsync()
    {
        if (!string.IsNullOrWhiteSpace(ServerUrl))
        {
            _apiService.BaseUrl = ServerUrl.Trim();
            IsConfiguringServer = false;
            var loc = MobileLocalizationService.Shared;
            await Shell.Current.DisplayAlertAsync(
                loc.T("Cập nhật", "Updated"),
                loc.T("Đã lưu địa chỉ máy chủ API.", "API server URL saved."),
                "OK");
        }
    }

    [RelayCommand]
    public async Task ContinueAsGuestAsync()
    {
        await Shell.Current.GoToAsync("//home");
    }

    [RelayCommand]
    public async Task OpenSettingsAsync()
    {
        await Shell.Current.GoToAsync("settings");
    }
}
