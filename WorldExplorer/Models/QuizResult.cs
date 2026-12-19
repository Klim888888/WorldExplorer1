using System.Text.Json.Serialization;

namespace WorldExplorer;

public class QuizResult
{
    public DateTimeOffset PlayedAt { get; set; }
    public int Correct { get; set; }
    public int Total { get; set; }

    [JsonIgnore]
    public string ScoreText => $"{Correct} / {Total}";

    [JsonIgnore]
    public string DateText => PlayedAt.ToLocalTime().ToString("g");

    [JsonIgnore]
    public bool IsValid => PlayedAt != default && Total == 10 && Correct >= 0 && Correct <= Total;
}
