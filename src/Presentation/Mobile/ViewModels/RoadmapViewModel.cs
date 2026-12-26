using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class RoadmapViewModel : BaseViewModel
{
    private readonly IApiService _apiService;

    public ObservableCollection<RoadmapModule> Modules { get; } = new();

    [ObservableProperty]
    private string headerTitleText = string.Empty;

    [ObservableProperty]
    private string headerSubtitleText = string.Empty;

    [ObservableProperty]
    private string bannerTitleText = string.Empty;

    [ObservableProperty]
    private string bannerDescriptionText = string.Empty;

    public RoadmapViewModel(IApiService apiService)
    {
        _apiService = apiService;
        RefreshLocalization();
    }

    public void RefreshLocalization()
    {
        var loc = MobileLocalizationService.Shared;
        Title = loc.T("Lộ Trình C# .NET", "C# .NET Roadmap");
        HeaderTitleText = loc.T("Lộ Trình Chuyên Nghiệp", "Professional Roadmap");
        HeaderSubtitleText = loc.T(
            "Con đường chuẩn hóa từ Zero đến Senior .NET Developer",
            "Structured path from Zero to Senior .NET Developer");
        BannerTitleText = loc.T(
            "4 Giai Đoạn Chinh Phục .NET 10",
            "4 Stages to Master .NET 10");
        BannerDescriptionText = loc.T(
            "Học tuần tự từng module để nắm vững từ cú pháp C#, tư duy OOP, kiến trúc EF Core đến thiết kế Web API enterprise.",
            "Progress module by module from C# syntax and OOP mindset to EF Core architecture and enterprise Web API design.");
    }

    [RelayCommand]
    public async Task LoadRoadmapAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var list = await _apiService.GetRoadmapAsync();
            Modules.Clear();
            foreach (var mod in list)
            {
                Modules.Add(mod);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading roadmap: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task OpenTutorialAsync(TutorialSummary? tutorial)
    {
        if (tutorial == null || string.IsNullOrEmpty(tutorial.Slug)) return;
        await Shell.Current.GoToAsync($"tutorialdetail?slug={tutorial.Slug}");
    }
}
