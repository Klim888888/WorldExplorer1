namespace WorldExplorer;

public partial class FavouritesPage : ContentPage
{
    public FavouritesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var saved = await StorageService.LoadAsync("favourites.json", new List<Country>());
        saved.RemoveAll(country => country == null);
        SavedList.ItemsSource = saved;
    }

    private async void CountrySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0) return;
        if (e.CurrentSelection[0] is Country country)
        {
            SavedList.SelectedItem = null;
            await AppShell.OpenCountryAsync(country);
        }
    }
}
