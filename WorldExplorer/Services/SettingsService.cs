namespace WorldExplorer;

public static class SettingsService
{
    public static AppSettings Current { get; private set; } = new AppSettings();

    public static async Task LoadAsync()
    {
        Current = await StorageService.LoadAsync("settings.json", new AppSettings());
        ApplyTheme();
    }

    public static async Task SaveAsync(AppSettings settings)
    {
        await StorageService.SaveAsync("settings.json", settings);
        Current = settings;
        ApplyTheme();
    }

    private static void ApplyTheme()
    {
        if (Application.Current == null) return;
        Application.Current.UserAppTheme = Current.DarkMode ? AppTheme.Dark : AppTheme.Light;
    }
}
