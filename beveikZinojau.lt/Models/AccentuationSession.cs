namespace beveikZinojau.lt.Models;

public class AccentuationSession : GameSession<string, int>
{
    private readonly Random rng;

    public AccentuationSession(int questionCount, IEnumerable<int> levels,
        string? userId, int? seed = null)
        : base(questionCount, levels, userId)
    {
        rng = new Random(seed ?? Random.Shared.Next());
    }

    public int NextRandom()
    {
        lock (_sync) { return rng.Next(); }
    }
}