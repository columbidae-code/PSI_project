using beveikZinojau.lt.Models;

namespace beveikZinojau.lt.Services.Accentuation;

public class AccentuationSession : GameSession<string, int>
{
    private readonly Random rng;

    public AccentuationSession(int questionCount, IEnumerable<int> levels,
        string? userId, int? seed = null, bool? isMultiplayer = null)
        : base(questionCount, levels, userId, isMultiplayer)
    {
        rng = new Random(seed ?? Random.Shared.Next());
    }

    public int NextRandom()
    {
        lock (_sync) { return rng.Next(); }
    }
}
