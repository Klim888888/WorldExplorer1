using System.Text.Json;
namespace WorldExplorer;
public static class StorageService
{
    public static async Task<T> LoadAsync<T>(string name, T fallback)
    {
        try
        {
            string path = Path.Combine(FileSystem.Current.AppDataDirectory, name);
            if (!File.Exists(path)) return fallback;
            string json = await File.ReadAllTextAsync(path);
            T? value = JsonSerializer.Deserialize<T>(json);
            if (value is null) return fallback;
            return value;
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        return fallback;
    }

    public static async Task SaveAsync<T>(string name, T data)
    {
        string path = Path.Combine(FileSystem.Current.AppDataDirectory, name);
        string temp = path + "." + Guid.NewGuid() + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(data));
            File.Move(temp, path, true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
}
