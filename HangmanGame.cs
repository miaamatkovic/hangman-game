
namespace HangmanGame1
{
    public enum GuessResult
    {
        Correct,
        Incorrect,
        AlreadyGuessed,
        Invalid,
        Won,
        Lost,
        GameOver
    }

    public class HangmanGame
    {
        public string Word { get; private set; } = "";
        public int Score { get; private set; }
        public int WrongGuesses { get; private set; }

        public const int MaxWrongGuesses = 6;

        private readonly HashSet<char> guessedLetters = new();

        public IReadOnlyCollection<char> GuessedLetters =>
            guessedLetters.ToArray();

        public bool IsLetterGuessed(char letter) =>
            guessedLetters.Contains(char.ToLowerInvariant(letter));

        public bool IsWon =>
            Word.Length > 0 &&
            Word.All(c => !char.IsLetter(c) ||
                guessedLetters.Contains(char.ToLowerInvariant(c)));

        public bool IsLost => WrongGuesses >= MaxWrongGuesses;

        public int RemainingAttempts =>
            MaxWrongGuesses - WrongGuesses;

        public void StartGame(string word)
        {
            Word = word;
            Score = 0;
            WrongGuesses = 0;
            guessedLetters.Clear();
        }

        public GuessResult GuessLetter(char letter)
        {
            if (IsWon || IsLost)
                return GuessResult.GameOver;

            if (!char.IsLetter(letter) || Word.Length == 0)
                return GuessResult.Invalid;

            letter = char.ToLowerInvariant(letter);

            if (!guessedLetters.Add(letter))
                return GuessResult.AlreadyGuessed;

            if (Word.ToLowerInvariant().Contains(letter))
            {
                Score += 10;

                return IsWon
                    ? GuessResult.Won
                    : GuessResult.Correct;
            }

            WrongGuesses++;
            Score -= 10;

            return IsLost
                ? GuessResult.Lost
                : GuessResult.Incorrect;
        }

        public GuessResult GuessWord(string guess)
        {
            if (IsWon || IsLost)
                return GuessResult.GameOver;

            if (string.IsNullOrWhiteSpace(guess) || Word.Length == 0)
                return GuessResult.Invalid;

            if (string.Equals(guess.Trim(), Word,
                StringComparison.OrdinalIgnoreCase))
            {
                Score += 50;

                foreach (char letter in Word)
                    guessedLetters.Add(char.ToLowerInvariant(letter));

                return GuessResult.Won;
            }

            WrongGuesses++;
            Score -= 10;

            return IsLost
                ? GuessResult.Lost
                : GuessResult.Incorrect;
        }
    }
}
