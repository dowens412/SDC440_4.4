using MauiBasicAuth_David_Owens_4_4.ViewModels;

namespace MauiBasicAuth_David_Owens_4_4.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}