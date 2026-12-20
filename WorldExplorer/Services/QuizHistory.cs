namespace WorldExplorer;

public static class QuizHistory
{
    private const string FileName = "quiz-history.json";
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public static async Task<List<QuizResult>> LoadAsync()
    {
        var entries = await StorageService.LoadAsync(FileName, new List<QuizResult>());
        var valid = new List<QuizResult>();
        foreach (QuizResult result in entries)
        {
            if (result != null && result.IsValid) valid.Add(result);
        }
        // New games are inserted at the beginning of the file.
        return valid;
    }

    public static async Task<string> SummaryAsync(List<QuizResult> entries)
    {
        // The old record is not a separate game.
        int best = await StorageService.LoadAsync("quiz-best.json", 0);
        if (best < 0 || best > 10) best = 0;
        int sum = 0;
        foreach (QuizResult game in entries)
        {
            sum += game.Correct;
            if (game.Correct > best) best = game.Correct;
        }

        string average = "—";
        if (entries.Count > 0)
        {
            double value = (double)sum / entries.Count;
            average = value.ToString("0.#");
        }
        return $"Games  {entries.Count}    Best  {best}/10    Average  {average}/10";
    }

    public static async Task<List<QuizResult>> SaveAsync(QuizResult result)
    {
        // Only one game can update the history file at a time.
        await Gate.WaitAsync();
        try
        {
            var entries = await LoadAsync();
            entries.Insert(0, result);
            await StorageService.SaveAsync(FileName, entries);
            return entries;
        }
        finally
        {
            Gate.Release();
        }
    }
}
