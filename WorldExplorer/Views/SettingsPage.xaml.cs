namespace WorldExplorer;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        AppSettings settings = SettingsService.Current;
        DarkMode.IsToggled = settings.DarkMode;
        Compact.IsToggled = settings.CompactNumbers;
        RegionPicker.ItemsSource = App.Explorer.Regions;
        SortPicker.ItemsSource = App.Explorer.SortOptions;
        RegionPicker.SelectedItem = settings.Region;
        SortPicker.SelectedItem = settings.Sort;
        if (File.Exists(settings.Avatar)) AvatarImage.Source = settings.Avatar;
    }

    private async void PickImage(object sender, EventArgs e)
    {
        PickButton.IsEnabled = false;
        SaveButton.IsEnabled = false;
        try
        {
            var options = new PickOptions { FileTypes = FilePickerFileType.Images };
            var file = await FilePicker.Default.PickAsync(options);
            if (file == null) return;

            string name = "avatar-" + Guid.NewGuid() + Path.GetExtension(file.FileName);
            string path = Path.Combine(FileSystem.Current.AppDataDirectory, name);
            using (var input = await file.OpenReadAsync())
            using (var output = File.Create(path))
            {
                await input.CopyToAsync(output);
            }

            var settings = SettingsService.Current;
            string previous = settings.Avatar;
            settings.Avatar = path;
            try
            {
                await SettingsService.SaveAsync(settings);
            }
            catch
            {
                settings.Avatar = previous;
                throw;
            }
            AvatarImage.Source = path;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Image error", ex.Message, "OK");
        }
        finally
        {
            PickButton.IsEnabled = true;
            SaveButton.IsEnabled = true;
        }
    }

    private async void SaveSettings(object sender, EventArgs e)
    {
        SaveButton.IsEnabled = false;
        PickButton.IsEnabled = false;
        try
        {
            var previous = SettingsService.Current;
            var updated = new AppSettings
            {
                DarkMode = DarkMode.IsToggled,
                CompactNumbers = Compact.IsToggled,
                Region = RegionPicker.SelectedItem as string ?? "All",
                Sort = SortPicker.SelectedItem as string ?? "Name",
                Avatar = previous.Avatar
            };

            await SettingsService.SaveAsync(updated);
            if (updated.Region != previous.Region) App.Explorer.SelectedRegion = updated.Region;
            if (updated.Sort != previous.Sort) App.Explorer.SelectedSort = updated.Sort;
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Settings error", ex.Message, "OK");
        }
        finally
        {
            SaveButton.IsEnabled = true;
            PickButton.IsEnabled = true;
        }
    }
}
