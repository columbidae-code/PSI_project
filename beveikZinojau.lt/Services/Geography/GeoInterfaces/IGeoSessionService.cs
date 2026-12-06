using beveikZinojau.lt.Models;
using beveikZinojau.lt.Services.Geography.GeoGameRecords;
using beveikZinojau.lt.Services.Geography.GeoModels;

namespace beveikZinojau.lt.Services.Geography.GeoInterfaces
{
    public interface IGeoSessionService
    {
        (GeoSessionCreated? Session, string? Error) CreateSession(GeoSessionCreateRequest request, string? userId = null);
        GameSession<GeoQuestionKey, string>? GetSession(Guid sessionId);
    }
}