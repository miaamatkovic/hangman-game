
using Xunit;
using HangmanGame1;

namespace HangmanGame.Tests
{
    public class HangmanGameTests
    {
        [Fact]
        public void CorrectLetter_IncreasesScore()
        {
            var game = new HangmanGame1.HangmanGame();
            game.StartGame("Hajduk");

            var result = game.GuessLetter('h');

            Assert.Equal(GuessResult.Correct, result);
            Assert.Equal(10, game.Score);
        }

        [Fact]
        public void IncorrectLetter_DecreasesScore()
        {
            var game = new HangmanGame1.HangmanGame();
            game.StartGame("Hajduk");

            var result = game.GuessLetter('z');

            Assert.Equal(GuessResult.Incorrect, result);
            Assert.Equal(-10, game.Score);
            Assert.Equal(1, game.WrongGuesses);
        }

        [Fact]
        public void RepeatedLetter_DoesNotChangeScore()
        {
            var game = new HangmanGame1.HangmanGame();
            game.StartGame("Hajduk");

            game.GuessLetter('h');
            var result = game.GuessLetter('H');

            Assert.Equal(GuessResult.AlreadyGuessed, result);
            Assert.Equal(10, game.Score);
        }

        [Fact]
        public void CorrectWord_WinsGame()
        {
            var game = new HangmanGame1.HangmanGame();
            game.StartGame("Hajduk");

            var result = game.GuessWord("hajduk");

            Assert.Equal(GuessResult.Won, result);
            Assert.True(game.IsWon);
            Assert.Equal(50, game.Score);
        }

        [Fact]
        public void SixWrongGuesses_LosesGame()
        {
            var game = new HangmanGame1.HangmanGame();
            game.StartGame("Hajduk");

            foreach (char letter in "bcfgxz")
            {
                game.GuessLetter(letter);
            }

            Assert.True(game.IsLost);
            Assert.Equal(0, game.RemainingAttempts);
        }

        [Fact]
        public void NewGame_ResetsGameState()
        {
            var game = new HangmanGame1.HangmanGame();
            game.StartGame("Hajduk");

            game.GuessLetter('h');
            game.GuessLetter('z');

            game.StartGame("Split");

            Assert.Equal(0, game.Score);
            Assert.Equal(0, game.WrongGuesses);
            Assert.Empty(game.GuessedLetters);
        }
    }
}
