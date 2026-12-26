using NET_Tutos.Mobile.ViewModels;

namespace NET_Tutos.Mobile.Views;

public partial class TutorialDetailPage : ContentPage
{
    private readonly TutorialDetailViewModel _viewModel;

    public TutorialDetailPage(TutorialDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.RefreshLocalization();
    }
}
