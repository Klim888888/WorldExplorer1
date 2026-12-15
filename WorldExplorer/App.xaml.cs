

namespace WorldExplorer
{
    public partial class App : Application
    {
        public static HttpClient Http { get; } = new HttpClient();

        // The pages share one list, even when the main screen is filtered.
        public static CountryViewModel Explorer { get; } = new CountryViewModel();

        public App()
        {
            InitializeComponent();

            // Some image servers refuse requests that don't say who is asking
            Http.DefaultRequestHeaders.UserAgent.ParseAdd("WorldExplorer/1.0");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
