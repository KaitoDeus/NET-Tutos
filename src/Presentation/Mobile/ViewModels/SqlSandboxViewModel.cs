using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NET_Tutos.Mobile.Core.Services;
using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.Services;

namespace NET_Tutos.Mobile.ViewModels;

public partial class SqlSandboxViewModel : BaseViewModel
{
    private readonly IApiService _apiService;

    private bool IsEnglish => MobileLocalizationService.IsCurrentEnglish;

    public event EventHandler<SqlExecutionResult?>? ResultChanged;

    public ObservableCollection<SqlChallengeItem> Challenges { get; } = new();
    public ObservableCollection<SqlTableSchemaItem> SchemaTables { get; } = new();

    public SqlExecutionResult? LastResult { get; private set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedChallenge))]
    private SqlChallengeItem? selectedChallenge;

    public bool HasSelectedChallenge => SelectedChallenge != null;

    [ObservableProperty]
    private string queryText = string.Empty;

    [ObservableProperty]
    private bool isSchemaExpanded;

    [ObservableProperty]
    private bool isHintVisible;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotRunning))]
    private bool isRunning;

    public bool IsNotRunning => !IsRunning;

    [ObservableProperty]
    private bool hasLoadError;

    [ObservableProperty]
    private string loadErrorMessage = string.Empty;

    [ObservableProperty]
    private bool hasResult;

    [ObservableProperty]
    private bool hasExecutionError;

    [ObservableProperty]
    private bool isChallengePassed;

    [ObservableProperty]
    private bool isChallengeFailed;

    [ObservableProperty]
    private bool hasTableRows;

    [ObservableProperty]
    private bool showNoRowsBanner;

    [ObservableProperty]
    private bool isTruncated;

    [ObservableProperty]
    private string resultBannerText = string.Empty;

    [ObservableProperty]
    private string resultMetaText = string.Empty;

    [ObservableProperty]
    private string subtitleText = string.Empty;

    [ObservableProperty]
    private string challengesHeaderText = string.Empty;

    [ObservableProperty]
    private string schemaToggleText = string.Empty;

    [ObservableProperty]
    private string hintToggleText = string.Empty;

    [ObservableProperty]
    private string queryEditorLabel = string.Empty;

    [ObservableProperty]
    private string queryPlaceholderText = string.Empty;

    [ObservableProperty]
    private string runButtonText = string.Empty;

    [ObservableProperty]
    private string resetButtonText = string.Empty;

    [ObservableProperty]
    private string resultsHeaderText = string.Empty;

    [ObservableProperty]
    private string noRowsText = string.Empty;

    [ObservableProperty]
    private string truncatedHintText = string.Empty;

    [ObservableProperty]
    private string retryButtonText = string.Empty;

    public SqlSandboxViewModel(IApiService apiService)
    {
        _apiService = apiService;
        ApplyLocalizedLabels();

        var weakSelf = new WeakReference<SqlSandboxViewModel>(this);
        MobileLocalizationService.Shared.LanguageChanged += (_, _) =>
        {
            if (weakSelf.TryGetTarget(out var vm))
            {
                MainThread.BeginInvokeOnMainThread(vm.OnLanguageChanged);
            }
        };
    }

    private void OnLanguageChanged()
    {
        ApplyLocalizedLabels();
        foreach (var challenge in Challenges)
        {
            challenge.RefreshLocalizedProperties();
        }

        if (LastResult != null)
        {
            UpdateResultBanner(LastResult);
        }
    }

    private void ApplyLocalizedLabels()
    {
        var en = IsEnglish;
        Title = "SQL Sandbox";
        SubtitleText = en
            ? "Read-only in-memory SQLite • Safe practice"
            : "SQLite chỉ đọc trong bộ nhớ • Thực hành an toàn";
        ChallengesHeaderText = en ? "SQL CHALLENGES" : "THỬ THÁCH SQL";
        UpdateSchemaToggleText();
        UpdateHintToggleText();
        QueryEditorLabel = en ? "SQL Query Editor (SELECT / WITH)" : "Trình soạn truy vấn SQL (SELECT / WITH)";
        QueryPlaceholderText = en
            ? "Write a read-only SELECT query..."
            : "Nhập câu truy vấn SELECT chỉ đọc...";
        RunButtonText = IsRunning
            ? (en ? "Running..." : "Đang chạy...")
            : (en ? "Run Query" : "Chạy SQL");
        ResetButtonText = en ? "Reset" : "Đặt lại";
        ResultsHeaderText = en ? "QUERY RESULTS" : "KẾT QUẢ TRUY VẤN";
        NoRowsText = en
            ? "Query succeeded but returned 0 rows."
            : "Truy vấn thành công nhưng không có dòng dữ liệu nào.";
        TruncatedHintText = en
            ? "Output truncated to 100 rows max."
            : "Kết quả đã giới hạn tối đa 100 dòng.";
        RetryButtonText = en ? "Retry" : "Thử lại";
    }

    private void UpdateSchemaToggleText()
    {
        var en = IsEnglish;
        var count = SchemaTables.Count;
        if (IsSchemaExpanded)
        {
            SchemaToggleText = en
                ? $"Hide Schema ({count} tables) ▲"
                : $"Ẩn Schema ({count} bảng) ▲";
        }
        else
        {
            SchemaToggleText = en
                ? $"Schema Reference ({count} tables) ▼"
                : $"Tham khảo Schema ({count} bảng) ▼";
        }
    }

    private void UpdateHintToggleText()
    {
        var en = IsEnglish;
        HintToggleText = IsHintVisible
            ? (en ? "Hide Hint" : "Ẩn gợi ý")
            : (en ? "Show Hint" : "Xem gợi ý");
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        HasLoadError = false;
        LoadErrorMessage = string.Empty;

        try
        {
            var schemaTask = _apiService.GetSqlSchemaAsync();
            var challengesTask = _apiService.GetSqlChallengesAsync();
            await Task.WhenAll(schemaTask, challengesTask);

            var schema = await schemaTask;
            var challenges = await challengesTask;

            SchemaTables.Clear();
            foreach (var table in schema)
            {
                SchemaTables.Add(table);
            }

            Challenges.Clear();
            foreach (var challenge in challenges)
            {
                Challenges.Add(challenge);
            }

            UpdateSchemaToggleText();

            if (Challenges.Count == 0 && SchemaTables.Count == 0)
            {
                HasLoadError = true;
                LoadErrorMessage = MobileTextFormatter.T(
                    MobileLocalizationService.CurrentLanguage,
                    "Không thể tải dữ liệu SQL Sandbox từ máy chủ API. Kiểm tra Cài đặt và thử lại.",
                    "Could not load SQL Sandbox data from the API server. Check Settings and retry.");
                return;
            }

            if (SelectedChallenge == null && Challenges.Count > 0)
            {
                SelectChallenge(Challenges[0]);
            }
        }
        catch (Exception ex)
        {
            HasLoadError = true;
            LoadErrorMessage = MobileTextFormatter.T(
                MobileLocalizationService.CurrentLanguage,
                $"Lỗi tải SQL Sandbox: {ex.Message}",
                $"Failed to load SQL Sandbox: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void SelectChallenge(SqlChallengeItem? challenge)
    {
        if (challenge == null) return;

        foreach (var item in Challenges)
        {
            item.IsSelected = item.Id == challenge.Id;
        }

        SelectedChallenge = challenge;
        QueryText = challenge.StarterQuery ?? string.Empty;
        IsHintVisible = false;
        UpdateHintToggleText();
        ClearResult();
    }

    [RelayCommand]
    private void ToggleSchema()
    {
        IsSchemaExpanded = !IsSchemaExpanded;
        UpdateSchemaToggleText();
    }

    [RelayCommand]
    private void ToggleHint()
    {
        IsHintVisible = !IsHintVisible;
        UpdateHintToggleText();
    }

    [RelayCommand]
    private void ResetQuery()
    {
        QueryText = SelectedChallenge?.StarterQuery ?? string.Empty;
        ClearResult();
    }

    [RelayCommand]
    private async Task RunQueryAsync()
    {
        if (IsRunning) return;

        if (string.IsNullOrWhiteSpace(QueryText))
        {
            var emptyResult = new SqlExecutionResult
            {
                IsSuccess = false,
                Error = MobileTextFormatter.T(
                    MobileLocalizationService.CurrentLanguage,
                    "Vui lòng nhập câu truy vấn SQL trước khi chạy.",
                    "Please enter a SQL query before running.")
            };
            ApplyResult(emptyResult);
            return;
        }

        IsRunning = true;
        ApplyLocalizedLabels();

        try
        {
            var result = await _apiService.ExecuteSqlAsync(QueryText, SelectedChallenge?.Id);
            ApplyResult(result);
        }
        finally
        {
            IsRunning = false;
            ApplyLocalizedLabels();
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private void ClearResult()
    {
        LastResult = null;
        HasResult = false;
        HasExecutionError = false;
        IsChallengePassed = false;
        IsChallengeFailed = false;
        HasTableRows = false;
        ShowNoRowsBanner = false;
        IsTruncated = false;
        ResultBannerText = string.Empty;
        ResultMetaText = string.Empty;
        ResultChanged?.Invoke(this, null);
    }

    private void ApplyResult(SqlExecutionResult result)
    {
        LastResult = result;
        HasResult = true;
        HasExecutionError = !result.IsSuccess;
        IsChallengePassed = result.IsSuccess && result.ChallengePassed == true;
        IsChallengeFailed = result.IsSuccess && result.ChallengePassed == false;
        HasTableRows = result.IsSuccess && result.Columns.Count > 0 && result.Rows.Count > 0;
        ShowNoRowsBanner = result.IsSuccess && result.Rows.Count == 0;
        IsTruncated = result.IsSuccess && result.Truncated;

        UpdateResultBanner(result);
        ResultChanged?.Invoke(this, result);
    }

    private void UpdateResultBanner(SqlExecutionResult result)
    {
        var en = IsEnglish;
        if (!result.IsSuccess)
        {
            ResultBannerText = string.IsNullOrWhiteSpace(result.Error)
                ? (en ? "Query execution failed." : "Thực thi truy vấn thất bại.")
                : result.Error;
            ResultMetaText = result.ExecutionTimeMs > 0 ? $"{result.ExecutionTimeMs} ms" : string.Empty;
            return;
        }

        var rowLabel = en
            ? (result.RowCount == 1 ? "1 row" : $"{result.RowCount} rows")
            : $"{result.RowCount} dòng";
        ResultMetaText = $"{rowLabel} • {result.ExecutionTimeMs} ms";

        if (result.ChallengePassed == true)
        {
            ResultBannerText = !string.IsNullOrWhiteSpace(result.ChallengeMessage)
                ? result.ChallengeMessage
                : (en ? "✓ Challenge passed!" : "✓ Vượt qua thử thách!");
        }
        else if (result.ChallengePassed == false)
        {
            ResultBannerText = !string.IsNullOrWhiteSpace(result.ChallengeMessage)
                ? result.ChallengeMessage
                : (en ? "Query ran, but result does not match expected output." : "Truy vấn chạy thành công nhưng kết quả chưa khớp đáp án.");
        }
        else
        {
            ResultBannerText = en ? "Query executed successfully." : "Thực thi truy vấn thành công.";
        }
    }
}
