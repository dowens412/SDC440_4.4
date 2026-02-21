using David_Owens_4_4.Models;

namespace David_Owens_4_4.Services;

public static class ItemStore
{
    private static readonly List<ItemModel> _items = new();

    public static List<ItemModel> GetAll() => _items;

    public static void Add(ItemModel item) => _items.Add(item);
}