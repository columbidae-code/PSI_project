using beveikZinojau.lt.Models;

namespace beveikZinojau.lt.Scoring
{
    public interface IScoringCalculator
    {
        int Calculate(bool isCorrect, DifficultyLevel difficulty, AnswerTiming timing);
        double GetDifficultyMultiplier(DifficultyLevel difficulty);
    }
}