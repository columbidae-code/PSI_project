namespace beveikZinojau.lt.Services.ServiceHelpers;

public record ModeStatisticsEntry(
    string Category,
    long TotalScore,
    int GamesPlayed,
    int TotalQuestions,
    int CorrectAnswers,
    double TotalAnswerTimeSeconds,
    int? BestStreak
);