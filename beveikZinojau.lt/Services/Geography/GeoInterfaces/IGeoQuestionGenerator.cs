using beveikZinojau.lt.Models;
using beveikZinojau.lt.Services.Geography.GeoGameRecords;

namespace beveikZinojau.lt.Services.Geography.GeoInterfaces
{
    public interface IGeoQuestionGenerator
    {
        IEnumerable<GeneratedGeoQuestion> GenerateCandidates(IReadOnlyList<string> questionTypes, IReadOnlyList<Country> countries);
    }
}