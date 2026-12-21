namespace WorldExplorer;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("details", typeof(CountryDetailsPage));
        Routing.RegisterRoute("favourites", typeof(FavouritesPage));
        Routing.RegisterRoute("compare", typeof(ComparePage));
        Routing.RegisterRoute("settings", typeof(SettingsPage));
        Routing.RegisterRoute("quiz", typeof(QuizPage));
        Routing.RegisterRoute("history", typeof(QuizHistoryPage));
    }

    public static async Task OpenCountryAsync(Country country)
    {
        var data = new Dictionary<string, object>();
        data.Add("Country", country);
        await Shell.Current.GoToAsync("details", data);
    }
}
