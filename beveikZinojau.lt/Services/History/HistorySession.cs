using beveikZinojau.lt.Models;

namespace beveikZinojau.lt.Services.History;

public class HistorySession : GameSession<string>
{
    public string Scope { get; }
    public string Period { get; }
    public DifficultyLevel Difficulty { get; }

    public HistorySession(int questionCount, string scope, string period,
        DifficultyLevel difficulty, string? userId)
        : base(questionCount, userId)
    {
        Scope = scope;
        Period = period;
        Difficulty = difficulty;
    }
}