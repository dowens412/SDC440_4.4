using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiBasicAuth_David_Owens_4_4.Services;

namespace MauiBasicAuth_David_Owens_4_4.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly ApiService _api;

    [ObservableProperty] private string username = "";
    [ObservableProperty] private string password = "";
    [ObservableProperty] private string message = "";

    public LoginViewModel(ApiService api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task Login()
    {
        // Clear any on-screen message (optional)
        Message = "";

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlert(
                "Missing Info",
                "User Name and Password are required.",
                "OK"
            );
            return;
        }

        var (ok, msg) = await _api.AuthenticateAsync(Username.Trim(), Password);

        if (!ok)
        {
            // Popup message (your requirement)
            await Shell.Current.DisplayAlert(
                "Login Failed",
                "Invalid username or password.",
                "OK"
            );

            // Optional: clear password after failed attempt
            Password = "";
            return;
        }

        await Shell.Current.GoToAsync("data");
    }

    [RelayCommand]
    private void Cancel()
    {
        Username = "";
        Password = "";
        Message = "";
    }
}