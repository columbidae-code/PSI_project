using beveikZinojau.lt.Services.Geography.GeoGameEnum;
using beveikZinojau.lt.Services.Geography.GeoGameRecords;

namespace beveikZinojau.lt.Services.Geography.GeoInterfaces
{
    public interface IGeoResultService
    {
        Task<(GeoGameResult? Result, GeoGameError Error)> GetResultAsync(Guid sessionId, Guid playerId);
    }
}