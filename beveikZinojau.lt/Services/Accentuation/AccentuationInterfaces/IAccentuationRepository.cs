using beveikZinojau.lt.Services.Accentuation.AccentuationModels;

namespace beveikZinojau.lt.Services.Accentuation.AccentuationInterfaces;

public interface IAccentuationRepository
{
    Task<IReadOnlyList<AccentuationEntry>> GetEntriesAsync(IReadOnlyCollection<int> levels,CancellationToken cancellationToken = default);
}