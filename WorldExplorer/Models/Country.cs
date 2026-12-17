using System.Text.Json.Serialization;

namespace WorldExplorer;

public class Country
{
    [JsonPropertyName("cca2")] public string? Cca2 { get; set; }
    [JsonPropertyName("cca3")] public string? Cca3 { get; set; }
    [JsonPropertyName("name")] public CountryName? Name { get; set; }
    [JsonPropertyName("capital")] public List<string>? Capital { get; set; }
    [JsonPropertyName("region")] public string? Region { get; set; }
    [JsonPropertyName("subregion")] public string? Subregion { get; set; }
    [JsonPropertyName("population")] public long Population { get; set; }
    [JsonPropertyName("area")] public double Area { get; set; }
    [JsonPropertyName("flags")] public CountryFlags? Flags { get; set; }
    [JsonPropertyName("languages")] public List<string>? Languages { get; set; }
    [JsonPropertyName("currencies")] public List<Currency>? Currencies { get; set; }
    [JsonPropertyName("borders")] public List<string>? Borders { get; set; }
    [JsonPropertyName("continents")] public List<string>? Continents { get; set; }
    [JsonPropertyName("latlng")] public List<double>? LatLng { get; set; }
    [JsonPropertyName("landlocked")] public bool Landlocked { get; set; }
    [JsonPropertyName("sovereign")] public bool Sovereign { get; set; }
    [JsonPropertyName("unMember")] public bool UnMember { get; set; }

    // The properties below are only for the screen

    [JsonIgnore]
    public string DisplayName
    {
        get
        {
            if (Name != null && Name.Common != null)
            {
                return Name.Common;
            }
            return "Unknown";
        }
    }
    
    // A few records have an empty Cca3 (Abkhazia, for example)
    [JsonIgnore]
    public string Id
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Cca3))
            {
                return Cca3;
            }
            return DisplayName;
        }
    }

    [JsonIgnore]
    public string CapitalText
    {
        get
        {
            if (Capital != null && Capital.Count > 0)
            {
                return string.Join(", ", Capital);
            }
            return "No capital";
        }
    }

    [JsonIgnore]
    public string LanguagesText
    {
        get
        {
            if (Languages != null && Languages.Count > 0)
            {
                return string.Join(", ", Languages);
            }
            return "No data";
        }
    }

    [JsonIgnore]
    public string CurrenciesText
    {
        get
        {
            if (Currencies == null || Currencies.Count == 0)
            {
                return "No data";
            }

            string text = "";
            foreach (Currency currency in Currencies)
            {
                if (text != "")
                {
                    text += ", ";
                }
                text += currency.Name + " (" + currency.Symbol + ")";
            }
            return text;
        }
    }

    // Using the PNG because the Image control doesn't handle SVG from a URL well.
    [JsonIgnore]
    public string? FlagUrl
    {
        get
        {
            if (Flags == null || string.IsNullOrWhiteSpace(Flags.Png))
            {
                return null;
            }
            return Flags.Png;
        }
    }

    [JsonIgnore]
    public string PopulationText => SettingsService.Current.CompactNumbers ? FormatCompact(Population) : Population.ToString("N0");

    [JsonIgnore]
    public string AreaText => (SettingsService.Current.CompactNumbers ? FormatCompact(Area) : Area.ToString("N0")) + " km²";

    [JsonIgnore]
    public string DensityText => Area > 0 && Population >= 0
        ? (Population / Area).ToString("N1") + " people/km²"
        : "No data";

    private static string FormatCompact(double value)
    {
        if (value < 1000)
            return value.ToString("N0");

        string[] units = { "", "K", "M", "B" };
        int index = 0;

        // Move up a unit if rounding would display 1000K or 1000M.
        while (Math.Round(value, 1, MidpointRounding.AwayFromZero) >= 1000 && index < units.Length - 1)
        {
            value /= 1000;
            index++;
        }

        return value.ToString("0.#") + units[index];
    }
}

public class CountryName
{
    [JsonPropertyName("common")] public string? Common { get; set; }
    [JsonPropertyName("official")] public string? Official { get; set; }
}

public class CountryFlags
{
    [JsonPropertyName("png")] public string? Png { get; set; }
    [JsonPropertyName("svg")] public string? Svg { get; set; }
}

public class Currency
{
    [JsonPropertyName("code")] public string? Code { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("symbol")] public string? Symbol { get; set; }
}
