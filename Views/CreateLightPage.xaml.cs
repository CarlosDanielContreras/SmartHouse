using SmartHouse.ViewModels;

namespace SmartHouse.Views;

public partial class CreateLightPage : ContentPage
{
    public CreateLightPage(CreateLightViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}