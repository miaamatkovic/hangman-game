
using System.Text.Json;

namespace HangmanGame1
{
    public class Highscore1
    {
        public class HighscoreEntry
        {
            public string PlayerName { get; set; } = "";
            public int Score { get; set; }
        }

        public class Highscore
        {
            private readonly string filePath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "HangmanGame",
                "highscores.json");

            public IReadOnlyList<HighscoreEntry> GetHighscores()
            {
                if (!File.Exists(filePath))
                    return new List<HighscoreEntry>();

                string json = File.ReadAllText(filePath);

                return JsonSerializer
                    .Deserialize<List<HighscoreEntry>>(json)
                    ?? new List<HighscoreEntry>();
            }

            public void AddHighscore(string playerName, int score)
            {
                var highscores = GetHighscores().ToList();

                highscores.Add(new HighscoreEntry
                {
                    PlayerName = playerName,
                    Score = score
                });

                highscores = highscores
                    .OrderByDescending(entry => entry.Score)
                    .Take(10)
                    .ToList();

                string json = JsonSerializer.Serialize(
                    highscores,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                Directory.CreateDirectory(
                    Path.GetDirectoryName(filePath)!);

                File.WriteAllText(filePath, json);
            }
        }
    }
}
