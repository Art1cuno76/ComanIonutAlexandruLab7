using System.Globalization;
using ComanIonutAlexandruLab7.Data;
using ComanIonutAlexandruLab7.Models;

namespace ComanIonutAlexandruLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value)
            && value is ShopList shopList)
        {
            BindingContext = shopList;
        }
        else
        {
            BindingContext = new ShopList();
        }
    }

    private async void OnSaveButtonClicked(
        object? sender,
        EventArgs e)
    {
        var shopList = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(shopList.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introduceți descrierea listei de cumpărături.",
                "OK");

            return;
        }

        string budgetText = (budgetEntry.Text ?? string.Empty)
            .Trim()
            .Replace(',', '.');

        bool validBudget = decimal.TryParse(
            budgetText,
            NumberStyles.AllowLeadingSign |
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out decimal budget);

        if (!validBudget || budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Introduceți un buget mai mare decât zero.",
                "OK");

            return;
        }

        shopList.Description = shopList.Description.Trim();
        shopList.Budget = budget;
        shopList.Date = DateTime.Now;

        try
        {
            await service.SaveShopListAsync(shopList);
            await Shell.Current.GoToAsync("..");
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Lista nu a putut fi salvată: {ex.Message}",
                "OK");
        }
    }

    private async void OnDeleteButtonClicked(
        object? sender,
        EventArgs e)
    {
        var shopList = (ShopList)BindingContext;

        if (shopList.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                $"Ștergeți lista „{shopList.Description}”?",
                "Da",
                "Nu");

            if (!confirm)
            {
                return;
            }

            try
            {
                await service.DeleteShopListAsync(shopList);
            }
            catch (HttpRequestException ex)
            {
                await DisplayAlertAsync(
                    "Eroare",
                    $"Lista nu a putut fi ștearsă: {ex.Message}",
                    "OK");

                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
}