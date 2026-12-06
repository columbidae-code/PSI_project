using beveikZinojau.lt.Services.Accentuation.AccentuationGameRecords;

namespace beveikZinojau.lt.Services.Accentuation.AccentuationInterfaces
{
    public interface IAccentuationSessionService
    {
        (AccentuationSessionCreated? Session, string? Error) CreateSession(AccentuationSessionCreateRequest request, string? userId = null);
        AccentuationSession? GetSession(Guid sessionId);
    }
}