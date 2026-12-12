
namespace HangmanGame1
{
    public class GameSession
    {
        public int TotalScore { get; private set; }

        public int CompletedRounds { get; private set; }

        public bool IsActive { get; private set; }

        public bool IsRoundFinished { get; private set; } = true;

        public void StartSession()
        {
            TotalScore = 0;
            CompletedRounds = 0;
            IsActive = true;
            IsRoundFinished = true;
        }

        public void StartRound()
        {
            if (!IsActive)
                StartSession();

            if (!IsRoundFinished)
                return;

            IsRoundFinished = false;
        }

        public void CompleteRound(int roundScore)
        {
            if (!IsActive || IsRoundFinished)
                return;

            TotalScore += roundScore;
            CompletedRounds++;

            IsRoundFinished = true;
        }

        public int GetCurrentTotal(int roundScore)
        {
            return TotalScore +
                (IsActive && !IsRoundFinished ? roundScore : 0);
        }

        public void EndSession()
        {
            IsActive = false;
            IsRoundFinished = true;
        }
    }
}
