using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace WorldExplorer;

public class CountryViewModel : INotifyPropertyChanged
{
    private const string DataUrl =
        "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";
 
    // Every country, never filtered. Countries below is what the screen shows.
    private List<Country> _allCountries = new();
    public List<Country> AllCountries => _allCountries;

    private ObservableCollection<Country> _countries = new();
    private bool _isLoading = false;
    private string _errorMessage = "";
    private string _searchText = "";
    private string _selectedRegion = "All";
    private string _selectedSort = "Name";

    public List<string> Regions { get; } = new List<string>
    {
        "All", "Africa", "Americas", "Antarctic", "Asia", "Europe", "Oceania"
    };

    public List<string> SortOptions { get; } = new List<string>
    {
        "Name", "Population", "Area"
    };

    public string ResultsText => _allCountries.Count == 0 ? "" :
        Countries.Count == 0 ? "No countries found. Try another name or region." :
        $"{Countries.Count} of {_allCountries.Count} countries";

    public ObservableCollection<Country> Countries
    {
        get => _countries;
        set
        {
            _countries = value;
            OnPropertyChanged(nameof(ResultsText));
            OnPropertyChanged();
        }
    }

    public bool CanRetry => !IsLoading && _allCountries.Count == 0 && ErrorMessage.Length > 0;
    public bool HasError => ErrorMessage.Length > 0;

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged(nameof(CanRetry));
            OnPropertyChanged();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            _errorMessage = value;
            OnPropertyChanged(nameof(HasError));
            OnPropertyChanged(nameof(CanRetry));
            OnPropertyChanged();
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            // An Entry can give us null, so turn that into an empty string.
            _searchText = value ?? "";
            OnPropertyChanged();
            ApplyFilters();
            SaveFilters();
        }
    }

    public string SelectedRegion
    {
        get => _selectedRegion;
        set
        {
            // A Picker can set null when its list changes, so ignore that.
            if (value == null) return;

            _selectedRegion = value;
            OnPropertyChanged();
            ApplyFilters();
            SaveFilters();
        }
    }

    public string SelectedSort
    {
        get => _selectedSort;
        set
        {
            if (value == null) return;

            _selectedSort = value;
            OnPropertyChanged();
            ApplyFilters();
            SaveFilters();
        }
    }

    private bool _ready;
    public async Task RestoreFiltersAsync()
    {
        var defaults = SettingsService.Current;
        var fallback = new BrowseFilters { Region = defaults.Region, Sort = defaults.Sort };
        var saved = await StorageService.LoadAsync("filters.json", fallback);
        // Use the previous JSON file as a fallback on the first V5 launch.
        SearchText = Preferences.Default.Get("browse.search", saved.Search ?? "");
        string region = Preferences.Default.Get("browse.region", saved.Region ?? "All");
        string sort = Preferences.Default.Get("browse.sort", saved.Sort ?? "Name");
        SelectedRegion = Regions.Contains(region) ? region : "All";
        SelectedSort = SortOptions.Contains(sort) ? sort : "Name";
        _ready = true;
    }

    private void SaveFilters()
    {
        if (!_ready) return;
        try
        {
            Preferences.Default.Set("browse.search", SearchText);
            Preferences.Default.Set("browse.region", SelectedRegion);
            Preferences.Default.Set("browse.sort", SelectedSort);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            ErrorMessage = "Could not save your filters.";
        }
    }

    private bool HasCountries(List<Country>? list)
    {
        if (list == null || list.Count == 0) return false;
        foreach (Country item in list)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Name?.Common)) return false;
        }
        return true;
    }

    public async Task LoadCountriesAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        ErrorMessage = "";

        string fileName = Path.Combine(FileSystem.Current.AppDataDirectory, "countries.json");

        try
        {
            // If we already saved a copy last time, use that.
            if (File.Exists(fileName))
            {
                try
                {
                    string cached = await File.ReadAllTextAsync(fileName);
                    List<Country>? cachedList = JsonSerializer.Deserialize<List<Country>>(cached);

                    if (cachedList != null && HasCountries(cachedList))
                    {
                        _allCountries = cachedList;
                        ApplyFilters();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    // The saved file is damaged, so just log it and download a new copy.
                    Debug.WriteLine("Cache problem: " + ex.Message);
                }
            }

            //Otherwise download it from the web.
            string json = await App.Http.GetStringAsync(DataUrl);
            List<Country>? downloaded = JsonSerializer.Deserialize<List<Country>>(json);

            if (downloaded == null || !HasCountries(downloaded))
            {
                ErrorMessage = "No country data was found.";
                return;
            }

            _allCountries = downloaded;
            ApplyFilters();

            //Save the raw JSON so next time we can skip the download.
            try
            {
                await File.WriteAllTextAsync(fileName, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                ErrorMessage = "Countries loaded, but the offline copy could not be saved.";
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            ErrorMessage = "Could not load countries. Check your connection and try again.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    // Builds the list the screen shows from the full list
    private void ApplyFilters()
    {
        var matches = new List<Country>();
        string search = SearchText.Trim();
        foreach (Country country in _allCountries)
        {
            bool inRegion = SelectedRegion == "All" || country.Region == SelectedRegion;
            bool inSearch = country.DisplayName.Contains(search, StringComparison.OrdinalIgnoreCase);
            if (inRegion && inSearch) matches.Add(country);
        }

        if (SelectedSort == "Population")
            Countries = new ObservableCollection<Country>(matches.OrderByDescending(c => c.Population));
        else if (SelectedSort == "Area")
            Countries = new ObservableCollection<Country>(matches.OrderByDescending(c => c.Area));
        else
            Countries = new ObservableCollection<Country>(matches.OrderBy(c => c.DisplayName));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
