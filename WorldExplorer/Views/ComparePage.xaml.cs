namespace WorldExplorer;

public partial class ComparePage : ContentPage
{
    private readonly List<Country> _countries = App.Explorer.AllCountries;

    public ComparePage()
    {
        InitializeComponent();
        var names = new List<string>();
        foreach (Country country in _countries) names.Add(country.DisplayName);
        LeftPicker.ItemsSource = names;
        RightPicker.ItemsSource = names;
    }

    private void UpdateComparison(object sender, EventArgs e)
    {
        Comparison.IsVisible = false;
        Message.IsVisible = true;
        if (LeftPicker.SelectedIndex < 0 || RightPicker.SelectedIndex < 0)
        {
            Message.Text = "Choose two countries";
            return;
        }

        Country first = _countries[LeftPicker.SelectedIndex];
        Country second = _countries[RightPicker.SelectedIndex];
        if (first.Id == second.Id)
        {
            Message.Text = "Choose two different countries.";
            return;
        }

        LeftCapitalText.Text = first.CapitalText;
        RightCapitalText.Text = second.CapitalText;
        LeftPopulationText.Text = first.PopulationText;
        RightPopulationText.Text = second.PopulationText;
        LeftAreaText.Text = first.AreaText;
        RightAreaText.Text = second.AreaText;
        LeftDensityText.Text = first.DensityText;
        RightDensityText.Text = second.DensityText;
        LeftRegion.Text = first.Region ?? "Unknown";
        RightRegion.Text = second.Region ?? "Unknown";
        Message.IsVisible = false;
        Comparison.IsVisible = true;
    }
}
