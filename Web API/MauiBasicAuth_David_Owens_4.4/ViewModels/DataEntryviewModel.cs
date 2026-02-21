using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiBasicAuth_David_Owens_4_4.Models;
using MauiBasicAuth_David_Owens_4_4.Services;

namespace MauiBasicAuth_David_Owens_4_4.ViewModels;

public partial class DataEntryViewModel : ObservableObject
{
    private readonly ApiService _api;

    [ObservableProperty] private string itemId = "";
    [ObservableProperty] private string itemName = "";
    [ObservableProperty] private string itemDescription = "";
    [ObservableProperty] private string message = "";

    public ObservableCollection<ItemModel> Items { get; } = new();

    public DataEntryViewModel(ApiService api)
    {
        _api = api;
    }

    [RelayCommand]
    private async Task Load()
    {
        Message = "";

        Items.Clear();
        var items = await _api.GetItemsAsync();

        foreach (var item in items)
            Items.Add(item);
    }

    [RelayCommand]
    private async Task Save()
    {
        Message = "";

        if (string.IsNullOrWhiteSpace(ItemId) ||
            string.IsNullOrWhiteSpace(ItemName) ||
            string.IsNullOrWhiteSpace(ItemDescription))
        {
            Message = "All fields are required.";
            return;
        }

        var item = new ItemModel
        {
            ItemId = ItemId.Trim(),
            ItemName = ItemName.Trim(),
            ItemDescription = ItemDescription.Trim()
        };

        var (ok, msg) = await _api.AddItemAsync(item);

        if (!ok)
        {
            Message = msg;
            return;
        }

        ItemId = "";
        ItemName = "";
        ItemDescription = "";

        await Load();
        Message = "Saved!";
    }
}