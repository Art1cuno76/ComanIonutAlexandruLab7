using ComanIonutAlexandruLab7.Data;
using ComanIonutAlexandruLab7.Models;

namespace ComanIonutAlexandruLab7;

public partial class ListEntryPage : ContentPage
{
    private readonly ShoppingListDatabase database;

    // Împiedică o căutare mai veche să înlocuiască rezultatele celei noi.
    private int searchVersion;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadShopListsAsync(searchBar.Text);
    }

    private async Task LoadShopListsAsync(string? text)
    {
        int currentVersion = ++searchVersion;

        var lists = await database.SearchShopListsAsync(
            text ?? string.Empty);

        if (currentVersion == searchVersion)
        {
            collectionView.ItemsSource = lists;
        }
    }

    private async void OnSearchTextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        await LoadShopListsAsync(e.NewTextValue);
    }

    private async void OnShopListAddedClicked(
        object? sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    private async void OnSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList shopList)
        {
            return;
        }

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = shopList
            });
    }
}