using beveikZinojau.lt.Services.ServiceHelpers;

namespace beveikZinojau.lt.Services
{
    public interface IGameResultService
    {
        Task<List<LeaderBoardEntry>> GetTopNUsersAsync(int NumberOfUsers);
        Task<List<StatisticsEntry>> GetUserStatsAsync(string username);
        Task<List<ModeStatisticsEntry>> GetUserStatsByModeAsync(string username, string mode);
        Task<PlayerSummary> GetUserSummaryAsync(string username);
    }
}