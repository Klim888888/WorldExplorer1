namespace WorldExplorer;

public partial class QuizHistoryPage : ContentPage
{
    public QuizHistoryPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var entries = await QuizHistory.LoadAsync();
        Summary.Text = await QuizHistory.SummaryAsync(entries);
        Results.ItemsSource = entries;
    }
}
