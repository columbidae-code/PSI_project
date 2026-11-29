using beveikZinojau.lt.Data;

namespace beveikZinojau.lt.Scoring
{
    public interface IStatsTracker
    {
        Task<int> GetOrCreateCategoryIdAsync(string categoryName);
        Task RecordGameAsync(AppGameResults results);
    }
}