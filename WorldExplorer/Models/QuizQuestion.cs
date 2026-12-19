namespace WorldExplorer;

public class QuizQuestion
{
    public string Prompt { get; set; } = "";
    public string Answer { get; set; } = "";
    public List<string> Options { get; set; } = new();
}
