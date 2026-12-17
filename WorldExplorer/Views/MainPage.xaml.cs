namespace WorldExplorer;

public partial class MainPage : ContentPage
{
    private readonly CountryViewModel _viewModel = App.Explorer;
    private bool _loaded;
    private bool _opening;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    private async void OpenSettings(object sender, EventArgs e)
    {
        await OpenPageAsync("settings");
    }

    private async void OpenQuiz(object sender, EventArgs e)
    {
        await OpenPageAsync("quiz");
    }

    private async void OpenCompare(object sender, EventArgs e)
    {
        await OpenPageAsync("compare");
    }

    private async void OpenFavourites(object sender, EventArgs e)
    {
        await OpenPageAsync("favourites");
    }

    private async Task OpenPageAsync(string route)
    {
        if (_opening) return;
        if (!_loaded || _viewModel.IsLoading)
        {
            await DisplayAlertAsync("Please wait", "Country data is loading.", "OK");
            return;
        }
        if (route == "compare" && _viewModel.AllCountries.Count < 2)
        {
            await DisplayAlertAsync("Compare", "Load at least two countries first.", "OK");
            return;
        }

        _opening = true;
        try
        {
            await Shell.Current.GoToAsync(route);
        }
        finally
        {
            _opening = false;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // OnAppearing runs every time the page is shown
        if (_loaded) return;
        _loaded = true;
        _viewModel.IsLoading = true;

        await SettingsService.LoadAsync();
        await _viewModel.RestoreFiltersAsync();
        _viewModel.IsLoading = false;
        await _viewModel.LoadCountriesAsync();
    }
    private async void RetryLoad(object sender, EventArgs e)
    {
        await _viewModel.LoadCountriesAsync();
    }

    private void ResetFilters(object sender, EventArgs e)
    {
        _viewModel.SearchText = "";
        _viewModel.SelectedRegion = "All";
        _viewModel.SelectedSort = "Name";
    }

    private async void CountrySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0 || _opening) return;
        if (e.CurrentSelection[0] is Country country)
        {
            ((CollectionView)sender).SelectedItem = null;
            _opening = true;
            try
            {
                await AppShell.OpenCountryAsync(country);
            }
            finally
            {
                _opening = false;
            }
        }
    }
}
