using NET_Tutos.Mobile.Models;
using NET_Tutos.Mobile.ViewModels;

namespace NET_Tutos.Mobile.Views;

public partial class SqlSandboxPage : ContentPage
{
    private readonly SqlSandboxViewModel _viewModel;
    private bool _hasLoaded;
    private bool _eventsSubscribed;

    public SqlSandboxPage(SqlSandboxViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_eventsSubscribed)
        {
            _viewModel.ResultChanged += OnResultChanged;
            if (Microsoft.Maui.Controls.Application.Current != null)
            {
                Microsoft.Maui.Controls.Application.Current.RequestedThemeChanged += OnRequestedThemeChanged;
            }

            _eventsSubscribed = true;
        }

        if (_viewModel.LastResult != null)
        {
            RebuildResultsTable(_viewModel.LastResult);
        }

        if (!_hasLoaded)
        {
            _hasLoaded = true;
            await _viewModel.LoadCommand.ExecuteAsync(null);
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (_eventsSubscribed)
        {
            _viewModel.ResultChanged -= OnResultChanged;
            if (Microsoft.Maui.Controls.Application.Current != null)
            {
                Microsoft.Maui.Controls.Application.Current.RequestedThemeChanged -= OnRequestedThemeChanged;
            }

            _eventsSubscribed = false;
        }
    }

    private void OnResultChanged(object? sender, SqlExecutionResult? result)
    {
        MainThread.BeginInvokeOnMainThread(() => RebuildResultsTable(result));
    }

    private void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        if (_viewModel.LastResult != null)
        {
            MainThread.BeginInvokeOnMainThread(() => RebuildResultsTable(_viewModel.LastResult));
        }
    }

    private void RebuildResultsTable(SqlExecutionResult? result)
    {
        ResultsTableGrid.Children.Clear();
        ResultsTableGrid.RowDefinitions.Clear();
        ResultsTableGrid.ColumnDefinitions.Clear();

        if (result == null || !result.IsSuccess || result.Columns.Count == 0 || result.Rows.Count == 0)
        {
            return;
        }

        var app = Microsoft.Maui.Controls.Application.Current;
        var effectiveTheme = app == null
            ? AppTheme.Dark
            : (app.UserAppTheme != AppTheme.Unspecified ? app.UserAppTheme : app.RequestedTheme);
        var isLight = effectiveTheme == AppTheme.Light;
        var headerBg = isLight ? Color.FromArgb("#EEF2FF") : Color.FromArgb("#1E1B4B");
        var headerText = isLight ? Color.FromArgb("#3730A3") : Color.FromArgb("#C7D2FE");
        var evenRowBg = isLight ? Color.FromArgb("#FFFFFF") : Color.FromArgb("#0F172A");
        var oddRowBg = isLight ? Color.FromArgb("#F8FAFC") : Color.FromArgb("#111827");
        var cellText = isLight ? Color.FromArgb("#0F172A") : Color.FromArgb("#E2E8F0");
        var dividerColor = isLight ? Color.FromArgb("#E2E8F0") : Color.FromArgb("#1E293B");

        for (var col = 0; col < result.Columns.Count; col++)
        {
            ResultsTableGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        }

        // Header row
        ResultsTableGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (var col = 0; col < result.Columns.Count; col++)
        {
            ResultsTableGrid.Add(
                CreateTableCell(result.Columns[col], headerBg, headerText, dividerColor, isBold: true),
                col,
                0);
        }

        // Data rows
        for (var rowIdx = 0; rowIdx < result.Rows.Count; rowIdx++)
        {
            ResultsTableGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var rowBg = rowIdx % 2 == 0 ? evenRowBg : oddRowBg;
            var row = result.Rows[rowIdx];

            for (var col = 0; col < result.Columns.Count; col++)
            {
                var value = col < row.Count ? row[col] : string.Empty;
                ResultsTableGrid.Add(
                    CreateTableCell(value, rowBg, cellText, dividerColor, isBold: false),
                    col,
                    rowIdx + 1);
            }
        }
    }

    private static View CreateTableCell(
        string text,
        Color backgroundColor,
        Color textColor,
        Color dividerColor,
        bool isBold)
    {
        var label = new Label
        {
            Text = text,
            TextColor = textColor,
            FontSize = 12,
            FontAttributes = isBold ? FontAttributes.Bold : FontAttributes.None,
            FontFamily = "monospace",
            Padding = new Thickness(12, 8),
            VerticalOptions = LayoutOptions.Center,
            LineBreakMode = LineBreakMode.NoWrap
        };

        return new Border
        {
            BackgroundColor = backgroundColor,
            Stroke = dividerColor,
            StrokeThickness = 0.5,
            Content = label
        };
    }
}
