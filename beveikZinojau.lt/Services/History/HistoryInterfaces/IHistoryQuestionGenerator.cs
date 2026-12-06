using beveikZinojau.lt.Models.Enums;
using beveikZinojau.lt.Services.History.HistoryGameRecords;
using beveikZinojau.lt.Services.History.HistoryModels;

namespace beveikZinojau.lt.Services.History.HistoryInterfaces
{
    public interface IHistoryQuestionGenerator
    {
        GeneratedHistoryTimeline? GenerateTimeline(string scope, string period, DifficultyLevel difficulty, IReadOnlyList<HistoryEvent> allEvents);
    }
}