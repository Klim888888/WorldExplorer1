namespace WorldExplorer;

public partial class QuizPage : ContentPage
{
    private const int Total = 10;
    private List<QuizQuestion> _questions = new();
    private int _round;
    private int _correct;
    private bool _answered;

    public QuizPage()
    {
        InitializeComponent();
        StartQuiz();
    }

    private void StartQuiz()
    {
        _round = 0;
        _correct = 0;
        _questions = QuestionBuilder.Create(App.Explorer.AllCountries, Total);
        ShowQuestion();
    }

    private void ShowQuestion()
    {
        _answered = false;
        Feedback.Text = "";
        NextButton.IsVisible = false;
        Answers.Children.Clear();
        QuizProgress.Progress = (double)_round / Total;
        ScoreLabel.Text = $"Question {_round + 1} of {Total}    Score  {_correct}";
        if (_questions.Count < Total)
        {
            QuestionLabel.Text = "Not enough data. Return to the country list and try again.";
            return;
        }

        QuizQuestion current = _questions[_round];
        QuestionLabel.Text = current.Prompt;
        foreach (string option in current.Options)
        {
            var button = new Button { Text = option, LineBreakMode = LineBreakMode.WordWrap };
            button.Clicked += AnswerClicked;
            Answers.Children.Add(button);
        }
    }

    private async void AnswerClicked(object sender, EventArgs e)
    {
        if (_answered || sender is not Button selected || selected.Parent != Answers) return;
        _answered = true;
        string answer = _questions[_round].Answer;
        _round++;
        if (selected.Text == answer)
        {
            _correct++;
            Feedback.Text = "Correct!";
        }
        else
        {
            Feedback.Text = "Correct answer: " + answer;
        }

        foreach (var child in Answers.Children)
        {
            if (child is Button button)
            {
                button.InputTransparent = true;
                button.TextColor = Colors.White;
                if (button.Text == answer) button.BackgroundColor = Color.FromArgb("#11734B");
                else if (button == selected) button.BackgroundColor = Color.FromArgb("#B32C36");
                else button.BackgroundColor = Color.FromArgb("#566573");
            }
        }

        QuizProgress.Progress = (double)_round / Total;
        ScoreLabel.Text = $"Answered {_round} of {Total}    Score  {_correct}";
        if (_round == Total) await FinishAsync();
        else NextButton.IsVisible = true;
    }

    private void NextQuestion(object sender, EventArgs e)
    {
        if (_answered && _round < Total) ShowQuestion();
    }

    private void RestartQuiz(object sender, EventArgs e)
    {
        StartQuiz();
    }

    private async void OpenHistory(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("history");
    }

    private async Task FinishAsync()
    {
        RestartButton.IsEnabled = false;
        HistoryButton.IsEnabled = false;
        QuestionLabel.Text = "Challenge finished!";
        ScoreLabel.Text = $"Score  {_correct} / {Total}";
        var result = new QuizResult
        {
            PlayedAt = DateTimeOffset.UtcNow, Correct = _correct, Total = Total
        };
        try
        {
            var entries = await QuizHistory.SaveAsync(result);
            ScoreLabel.Text += "\n" + await QuizHistory.SummaryAsync(entries);
        }
        catch (Exception ex)
        {
            ScoreLabel.Text += "\nCould not save result. " + ex.Message;
        }
        finally
        {
            RestartButton.IsEnabled = true;
            HistoryButton.IsEnabled = true;
        }
    }
}
