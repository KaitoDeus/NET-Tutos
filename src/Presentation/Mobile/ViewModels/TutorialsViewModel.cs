using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class TutorialsViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IApiService _apiService;

    [ObservableProperty]
    private string searchQuery = string.Empty;

    [ObservableProperty]
    private string selectedCategorySlug = string.Empty;

    [ObservableProperty]
    private string headerTitleText = string.Empty;

    [ObservableProperty]
    private string headerSubtitleText = string.Empty;

    [ObservableProperty]
    private string searchPlaceholderText = string.Empty;

    public ObservableCollection<CategoryItem> Categories { get; } = new();
    public ObservableCollection<TutorialSummary> Tutorials { get; } = new();

    private bool IsEnglish => MobileLocalizationService.IsCurrentEnglish;

    public TutorialsViewModel(IApiService apiService)
    {
        _apiService = apiService;
        RefreshLocalization();
    }

    public void RefreshLocalization()
    {
        var loc = MobileLocalizationService.Shared;
        Title = loc.T("Kho Bài Học", "Tutorials Library");
        HeaderTitleText = loc.T("Kho Bài Học Thực Chiến", "Hands-On Tutorials");
        HeaderSubtitleText = loc.T(
            "Khám phá các bài học chuyên sâu C# 14 & .NET 10",
            "Explore in-depth C# 14 & .NET 10 lessons");
        SearchPlaceholderText = loc.T(
            "Tìm kiếm bài học C#, cú pháp...",
            "Search C# tutorials, syntax...");

        if (Categories.Count > 0 && string.IsNullOrEmpty(Categories[0].Slug))
        {
            Categories[0].Name = loc.T("Tất cả", "All");
        }
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("category", out var cat) && cat is string catSlug)
        {
            SelectedCategorySlug = catSlug;
            LoadTutorialsCommand.Execute(null);
        }
    }

    [RelayCommand]
    public async Task LoadCategoriesAsync()
    {
        try
        {
            RefreshLocalization();
            var cats = await _apiService.GetCategoriesAsync();
            Categories.Clear();
            var allCat = new CategoryItem { Id = 0, Name = IsEnglish ? "All" : "Tất cả", Slug = "", IsSelected = string.IsNullOrEmpty(SelectedCategorySlug) };
            Categories.Add(allCat);
            foreach (var c in cats)
            {
                c.IsSelected = (c.Slug == SelectedCategorySlug);
                Categories.Add(c);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading categories: {ex.Message}");
        }
    }

    [RelayCommand]
    public async Task LoadTutorialsAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var categoryParam = string.IsNullOrEmpty(SelectedCategorySlug) ? null : SelectedCategorySlug;
            var searchParam = string.IsNullOrWhiteSpace(SearchQuery) ? null : SearchQuery.Trim();

            var list = await _apiService.GetTutorialsAsync(categoryParam, searchParam);
            Tutorials.Clear();
            foreach (var item in list)
            {
                Tutorials.Add(item);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading tutorials: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task SelectCategoryAsync(CategoryItem? category)
    {
        if (category == null) return;
        SelectedCategorySlug = category.Slug;
        foreach (var c in Categories)
        {
            c.IsSelected = (c.Slug == SelectedCategorySlug);
        }
        await LoadTutorialsAsync();
    }

    [RelayCommand]
    public async Task PerformSearchAsync()
    {
        await LoadTutorialsAsync();
    }

    [RelayCommand]
    public async Task OpenTutorialAsync(TutorialSummary? tutorial)
    {
        if (tutorial == null) return;
        await Shell.Current.GoToAsync($"tutorialdetail?slug={tutorial.Slug}");
    }
}
