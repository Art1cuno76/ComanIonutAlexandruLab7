using System.Globalization;
using SQLite;
using ComanIonutAlexandruLab7.Data;
using ComanIonutAlexandruLab7.Models;

namespace ComanIonutAlexandruLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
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

        // Acceptăm atât virgula, cât și punctul ca separator zecimal.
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
            await database.SaveShopListAsync(shopList);

            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException ex)
            when (ex.Result == SQLite3.Result.Constraint)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Există deja o listă cu această descriere.",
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

            await database.DeleteShopListAsync(shopList);
        }

        await Shell.Current.GoToAsync("..");
    }
}