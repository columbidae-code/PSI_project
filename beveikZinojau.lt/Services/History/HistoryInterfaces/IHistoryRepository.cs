using beveikZinojau.lt.Services.History.HistoryModels;

namespace beveikZinojau.lt.Services.History.HistoryInterfaces;

public interface IHistoryRepository
{
    Task<IReadOnlyList<HistoryEvent>> GetEventsAsync(CancellationToken cancellationToken = default);
}