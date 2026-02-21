using MauiBasicAuth_David_Owens_4_4.ViewModels;

namespace MauiBasicAuth_David_Owens_4_4.Views;

public partial class DataEntryPage : ContentPage
{
    public DataEntryPage(DataEntryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}