namespace WorldExplorer;

[QueryProperty(nameof(SelectedCountry), "Country")]
public partial class CountryDetailsPage : ContentPage
{
    public Country? SelectedCountry { get; set; }

    public CountryDetailsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (SelectedCountry == null) return;
        BindingContext = SelectedCountry;
        Title = SelectedCountry.DisplayName;
        Neighbours.Text = GetNeighbours(SelectedCountry);
    }

    private string GetNeighbours(Country country)
    {
        var names = new List<string>();
        if (country.Borders == null) return "No land borders listed";

        foreach (string code in country.Borders)
        {
            if (string.IsNullOrWhiteSpace(code)) continue;
            string name = code;
            foreach (Country other in App.Explorer.AllCountries)
            {
                if (string.Equals(other.Cca3, code, StringComparison.OrdinalIgnoreCase))
                {
                    name = other.DisplayName;
                    break;
                }
            }
            names.Add(name);
        }
        if (names.Count == 0) return "No land borders listed";
        names.Sort();
        return string.Join(", ", names);
    }

    private async void ToggleFavourite(object sender, EventArgs e)
    {
        Country? country = SelectedCountry;
        if (country == null || !FavouriteButton.IsEnabled) return;
        FavouriteButton.IsEnabled = false;
        try
        {
            var saved = await StorageService.LoadAsync("favourites.json", new List<Country>());
            saved.RemoveAll(item => item == null);
            int removed = saved.RemoveAll(item => item.Id == country.Id);
            if (removed == 0) saved.Add(country);

            await StorageService.SaveAsync("favourites.json", saved);
            string message = removed == 0 ? "Added to favourites" : "Removed from favourites";
            await DisplayAlertAsync("Favourites", message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Could not save favourites", ex.Message, "OK");
        }
        finally
        {
            FavouriteButton.IsEnabled = true;
        }
    }
}
