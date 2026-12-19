namespace WorldExplorer;

public static class QuestionBuilder
{
    private static readonly Random RandomNumber = new Random();

    public static List<QuizQuestion> Create(List<Country> countries, int count)
    {
        var capitals = new List<Country>();
        var regions = new List<Country>();
        var populations = new List<Country>();
        var names = new List<string>();
        var sizes = new List<long>();

        foreach (Country country in countries)
        {
            if (country == null || string.IsNullOrWhiteSpace(country.Name?.Common)) continue;
            if (names.Contains(country.DisplayName)) continue;
            names.Add(country.DisplayName);

            if (country.Capital != null && country.Capital.Count == 1 &&
                !string.IsNullOrWhiteSpace(country.Capital[0]))
            {
                capitals.Add(country);
            }
            if (!string.IsNullOrWhiteSpace(country.Region)) regions.Add(country);

            // Different population values prevent a tie for first place.
            if (country.Population > 0 && !sizes.Contains(country.Population))
            {
                populations.Add(country);
                sizes.Add(country.Population);
            }
        }

        var questions = new List<QuizQuestion>();
        for (int i = 0; i < count; i++)
        {
            QuizQuestion? question = null;
            if (i % 3 == 1) question = MakeChoice(regions, true);
            if (i % 3 == 2) question = MakePopulation(populations);

            if (question == null) question = MakeChoice(capitals, false);
            if (question == null) question = MakeChoice(regions, true);
            if (question == null) question = MakePopulation(populations);
            if (question == null) break;

            questions.Add(question);
        }
        return questions;
    }

    private static QuizQuestion? MakeChoice(List<Country> pool, bool askRegion)
    {
        if (pool.Count == 0) return null;
        Country country = pool[RandomNumber.Next(pool.Count)];
        var question = new QuizQuestion();
        if (askRegion)
        {
            question.Prompt = "Which region is " + country.DisplayName + " in?";
            question.Answer = country.Region ?? "";
        }
        else
        {
            question.Prompt = "What is the capital of " + country.DisplayName + "?";
            question.Answer = country.CapitalText;
        }

        var wrongAnswers = new List<string>();
        foreach (Country other in pool)
        {
            string value = askRegion ? (other.Region ?? "") : other.CapitalText;
            if (value != question.Answer && !wrongAnswers.Contains(value))
                wrongAnswers.Add(value);
        }
        if (wrongAnswers.Count < 3) return null;

        for (int i = 0; i < 3; i++)
        {
            int index = RandomNumber.Next(wrongAnswers.Count);
            question.Options.Add(wrongAnswers[index]);
            wrongAnswers.RemoveAt(index);
        }
        question.Options.Insert(RandomNumber.Next(4), question.Answer);
        if (pool.Count > 10) pool.Remove(country);
        return question;
    }

    private static QuizQuestion? MakePopulation(List<Country> pool)
    {
        if (pool.Count < 4) return null;
        var available = new List<Country>(pool);
        var question = new QuizQuestion();
        question.Prompt = "Which country has the largest population?";
        long largest = 0;

        for (int i = 0; i < 4; i++)
        {
            int index = RandomNumber.Next(available.Count);
            Country country = available[index];
            available.RemoveAt(index);
            question.Options.Add(country.DisplayName);
            if (country.Population > largest)
            {
                largest = country.Population;
                question.Answer = country.DisplayName;
            }
        }
        return question;
    }
}
