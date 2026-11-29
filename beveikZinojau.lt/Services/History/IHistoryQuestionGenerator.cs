using beveikZinojau.lt.Models;
using beveikZinojau.lt.Services.History.HistoryGameRecords;

namespace beveikZinojau.lt.Services.History
{
    public interface IHistoryQuestionGenerator
    {
        GeneratedHistoryTimeline? GenerateTimeline(string scope, string period, DifficultyLevel difficulty, IReadOnlyList<HistoryEvent> allEvents);
    }
}