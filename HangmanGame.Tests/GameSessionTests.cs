
using HangmanGame1;
using Xunit;

namespace HangmanGame.Tests
{
    public class GameSessionTests
    {
        [Fact]
        public void NewSession_HasCorrectInitialState()
        {
            GameSession session = new();

            Assert.Equal(0, session.TotalScore);
            Assert.Equal(0, session.CompletedRounds);
            Assert.False(session.IsActive);
            Assert.True(session.IsRoundFinished);
        }

        [Fact]
        public void StartRound_ActivatesSession()
        {
            GameSession session = new();

            session.StartRound();

            Assert.True(session.IsActive);
            Assert.False(session.IsRoundFinished);
        }

        [Fact]
        public void CompleteRound_AddsScoreAndIncrementsRounds()
        {
            GameSession session = new();

            session.StartRound();
            session.CompleteRound(50);

            Assert.Equal(50, session.TotalScore);
            Assert.Equal(1, session.CompletedRounds);
            Assert.True(session.IsRoundFinished);
        }

        [Fact]
        public void MultipleRounds_AccumulateTotalScore()
        {
            GameSession session = new();

            session.StartRound();
            session.CompleteRound(50);

            session.StartRound();
            session.CompleteRound(70);

            session.StartRound();
            session.CompleteRound(30);

            Assert.Equal(150, session.TotalScore);
            Assert.Equal(3, session.CompletedRounds);
        }

        [Fact]
        public void CompleteRound_PreventsDuplicateScoring()
        {
            GameSession session = new();

            session.StartRound();

            session.CompleteRound(50);
            session.CompleteRound(50);

            Assert.Equal(50, session.TotalScore);
            Assert.Equal(1, session.CompletedRounds);
        }

        [Fact]
        public void GetCurrentTotal_IncludesActiveRoundScore()
        {
            GameSession session = new();

            session.StartRound();
            session.CompleteRound(50);

            session.StartRound();

            int total = session.GetCurrentTotal(20);

            Assert.Equal(70, total);
            Assert.Equal(50, session.TotalScore);
        }

        [Fact]
        public void GetCurrentTotal_DoesNotCountFinishedRoundTwice()
        {
            GameSession session = new();

            session.StartRound();
            session.CompleteRound(50);

            int total = session.GetCurrentTotal(50);

            Assert.Equal(50, total);
        }

        [Fact]
        public void EndSession_PreservesCompletedRoundsAndScore()
        {
            GameSession session = new();

            session.StartRound();
            session.CompleteRound(50);

            session.EndSession();

            Assert.False(session.IsActive);
            Assert.True(session.IsRoundFinished);
            Assert.Equal(50, session.TotalScore);
            Assert.Equal(1, session.CompletedRounds);
        }

        [Fact]
        public void EndSession_ExcludesUnfinishedRound()
        {
            GameSession session = new();

            session.StartRound();
            session.CompleteRound(50);

            session.StartRound();

            Assert.Equal(80, session.GetCurrentTotal(30));

            session.EndSession();

            Assert.Equal(50, session.TotalScore);
            Assert.Equal(50, session.GetCurrentTotal(30));
            Assert.Equal(1, session.CompletedRounds);
        }

        [Fact]
        public void NewSession_ResetsPreviousScoreAndRounds()
        {
            GameSession session = new();

            session.StartRound();
            session.CompleteRound(100);

            session.EndSession();
            session.StartRound();

            Assert.Equal(0, session.TotalScore);
            Assert.Equal(0, session.CompletedRounds);
            Assert.True(session.IsActive);
            Assert.False(session.IsRoundFinished);
        }

        [Fact]
        public void CompleteRound_WithoutActiveSession_DoesNothing()
        {
            GameSession session = new();

            session.CompleteRound(100);

            Assert.Equal(0, session.TotalScore);
            Assert.Equal(0, session.CompletedRounds);
            Assert.False(session.IsActive);
        }

        [Fact]
        public void StartRound_DoesNotResetActiveSession()
        {
            GameSession session = new();

            session.StartRound();
            session.CompleteRound(50);

            session.StartRound();
            session.StartRound();

            Assert.Equal(50, session.TotalScore);
            Assert.Equal(1, session.CompletedRounds);
            Assert.False(session.IsRoundFinished);
        }
    }
}
