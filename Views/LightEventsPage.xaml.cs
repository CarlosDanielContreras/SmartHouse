using SmartHouse.ViewModels;

namespace SmartHouse.Views;

public partial class LightEventsPage : ContentPage
{
    private readonly LightEventsViewModel _viewModel;

    public LightEventsPage(LightEventsViewModel viewModel)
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