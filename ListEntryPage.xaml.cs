using AndroneLarisaLab7_2.Data;
using AndroneLarisaLab7_2.Models;
using Microsoft.Maui.Controls.PlatformConfiguration.WindowsSpecific;

namespace AndroneLarisaLab7_2;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadShopListsAsync();
    }

    // incarca toate listele sau, daca exista text in SearchBar, doar rezultatele cautarii
    async Task LoadShopListsAsync()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            string text = searchBar.Text ?? string.Empty;

            collectionView.ItemsSource = string.IsNullOrWhiteSpace(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    // Sarcina 1 - cautare la apasarea butonului de cautare
    async void OnSearchButtonPressed(object? sender, EventArgs e)
    {
        await LoadShopListsAsync();
    }

    // Sarcina 1 - cand textul este sters, afisam din nou toate listele
    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
            await LoadShopListsAsync();
    }

    // Sarcina 3 - tragere in jos pentru reimprospatare
    async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadShopListsAsync();
        refreshView.IsRefreshing = false;
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}