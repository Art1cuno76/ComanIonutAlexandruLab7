using ComanIonutAlexandruLab7.Data;
using ComanIonutAlexandruLab7.Models;

namespace ComanIonutAlexandruLab7;

public partial class ListEntryPage : ContentPage
{
    private readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadShopListsAsync(searchBar.Text);
    }

    private async Task LoadShopListsAsync(string? text)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync(
                "Fără conexiune",
                "Verificați conexiunea la internet.",
                "OK");

            return;
        }

        try
        {
            collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text.Trim());
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}",
                "OK");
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
    private async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await LoadShopListsAsync(searchBar.Text);
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }
}