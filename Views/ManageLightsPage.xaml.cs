using SmartHouse.ViewModels;

namespace SmartHouse.Views;

public partial class ManageLightsPage : ContentPage
{
    private readonly ManageLightsViewModel _viewModel;

    public ManageLightsPage(ManageLightsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }
}