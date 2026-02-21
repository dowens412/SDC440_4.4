using MauiBasicAuth_David_Owens_4_4.Views;

namespace MauiBasicAuth_David_Owens_4_4;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("data", typeof(DataEntryPage));
    }
}